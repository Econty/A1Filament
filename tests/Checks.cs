using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

class Checks
{
    static void Expect(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static void Main()
    {
        var json = new JavaScriptSerializer();
        var db = new DB();
        var task = (Dictionary<string, object>)json.DeserializeObject(@"{
            'id':1, 'status':2, 'weight':32.5, 'amsMapping':[2,0],
            'amsDetailMapping':[
              {'ams':2,'targetColor':'000000FF','filamentType':'PETG','weight':20},
              {'ams':0,'targetColor':'FFFFFFFF','filamentType':'PLA','weight':12.5}
            ]}");
        Tracker.Merge(db,task);
        Tracker.Merge(db,task);
        db=json.Deserialize<DB>(json.Serialize(db));
        Expect(Tracker.Used(db,"PLA #FFFFFF")==12.5m && Tracker.Used(db,"PETG #000000")==20m, "Spool weights or deduplication");
        task["id"]=2;
        task["status"]=3;
        Tracker.Merge(db,task);
        Expect(db.jobs["2"].used.Count==0,"Aborted job");
        task["status"]=4;
        Tracker.Merge(db,task);
        Expect(db.jobs["2"].used.Count==0 && db.jobs["2"].tools["0"].slot=="2","Live job");
        task["status"]=2;
        task["weight"]=99;
        Tracker.Merge(db,task);
        Expect(db.jobs["2"].used.Count==0,"Inconsistent weight");
        Locale.Apply(true,false);
        Expect(Locale.T("Печатается")=="Printing" && Locale.T("Белый")=="White","English");
        Locale.Apply(false,false);
        Expect(Locale.T("Печатается")=="Печатается","Russian");
        Console.WriteLine("All checks passed.");
    }
}
