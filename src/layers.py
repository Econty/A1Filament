import sys,ssl,socket,ftplib,json,ipaddress,os,io,zipfile,re
class PrinterFTP(ftplib.FTP_TLS):
 def connect_printer(self,host,serial):
  self.host=host
  self.serial=serial
  self.timeout=8
  raw=socket.create_connection((host,990),timeout=8)
  self.af=raw.family
  self.sock=self.context.wrap_socket(raw,server_hostname=serial)
  self.file=self.sock.makefile('r',encoding='utf-8')
  self.welcome=self.getresp()
 def ntransfercmd(self,cmd,rest=None):
  raw,size=ftplib.FTP.ntransfercmd(self,cmd,rest)
  return self.context.wrap_socket(raw,server_hostname=self.serial,session=self.sock.session),size
def main():
 data=json.loads(sys.stdin.buffer.readline())
 ip=data['ip']
 if not any(ipaddress.ip_address(ip) in ipaddress.ip_network(n) for n in ('10.0.0.0/8','172.16.0.0/12','192.168.0.0/16')): return
 if not data['access'] or any(x in data['name'] for x in ('/','\\','\r','\n','\x00')): return
 ctx=ssl.create_default_context(cafile=os.path.join(os.environ['ProgramFiles'],'Bambu Studio','resources','cert','printer.cer'))
 ctx.verify_flags &= ~ssl.VERIFY_X509_STRICT
 with PrinterFTP(context=ctx,timeout=8) as ftp:
  ftp.connect_printer(ip,data['serial'])
  ftp.login('bblp',data['access'])
  ftp.prot_p()
  ftp.cwd('/cache')
  files=ftp.nlst()
  name=data['name']
  if not name.lower().endswith(('.3mf','.gcode')):return
  stem=name.rsplit('.',1)[0]
  exact=[stem+'_plate_'+str(data['plate'])+'.gcode',name,stem+'.gcode']
  choice=next((x for x in exact if x in files),None)
  if not choice:return
  ftp.voidcmd('TYPE I')
  size=ftp.size(choice)
  if not size or size>48*1024**2:return
  buf=io.BytesIO()
  def add(block):
   if buf.tell()+len(block)>size: raise ValueError()
   buf.write(block)
  ftp.retrbinary('RETR '+choice,add,65536)
  if buf.tell()!=size:return
 buf.seek(0)
 if zipfile.is_zipfile(buf):
  with zipfile.ZipFile(buf) as z:
   item=z.getinfo('Metadata/plate_'+str(data['plate'])+'.gcode')
   if item.file_size>180*1024**2:return
   with z.open(item) as f: return parse(f,data['layers'])
 buf.seek(0)
 return parse(buf,data['layers'])
def parse(lines, total):
    # Aggregate net extrusion in execution order, including purge moves.
    tool,layer,pc=0,0,0
    rel,e,owed=True,0.,0.
    weights=[]; bins={}; ids=[]
    for raw in lines:
        if len(raw)>2000000: raise ValueError()
        s=raw.decode('ascii','ignore').strip()
        if not s: continue
        if s.startswith(';'):
            if s.startswith('; total filament weight [g]'):
                weights=[float(x) for x in s.split(':')[1].split(',')]
            elif s.startswith('; filament:'):
                ids=[int(x)-1 for x in s.split(':')[1].split(',')]
            elif s.startswith('; layer num/total_layer_count:'):
                layer,count=map(int,s.split(':')[1].split('/'))
                if count!=total: raise ValueError()
            continue
        cmd=s.split(';',1)[0].strip().upper()
        if cmd.startswith('M73 '):
            match=re.search(r'\bP(\d+)',cmd)
            if match: pc=max(pc,int(match[1]))
        elif cmd.startswith('M620 S') and layer==0:
            m=re.match(r'M620 S(\d+)',cmd)
            if m and int(m[1])<16: tool=int(m[1])
        elif re.fullmatch('T[0-9]+',cmd) and int(cmd[1:])<16:
            tool=int(cmd[1:]);owed=0.
        elif cmd in ('M82','M83'): rel=cmd=='M83'
        elif layer and cmd.startswith(('G0 ','G1 ','G2 ','G3 ','G92 ')) and 'E' in cmd:
            m=re.search(r'\bE([-+0-9.]+)',cmd)
            if not m: continue
            val=float(m[1])
            if cmd.startswith('G92 '): e=val;continue
            step=val if rel else val-e
            e=e+step
            gain=step-owed
            owed=max(0.,-gain)
            if gain>0:
                key=(layer,pc,tool)
                bins[key]=bins.get(key,0.)+gain
    if layer!=total or not bins or pc<99 or len(bins)>40000: raise ValueError()
    if len(ids)!=len(weights): ids=list(range(len(weights)))
    return dict(weights=dict(zip(ids,weights)),bins=[[*k,round(v,5)] for k,v in bins.items()])

if __name__=='__main__':
 try:print(json.dumps(main(),allow_nan=False,separators=(',',':')))
 except Exception:print('null')


