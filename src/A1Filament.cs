using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using D = System.Collections.Generic.Dictionary<string, object>;
[assembly:System.Reflection.AssemblyTitle("A1Filament")]
[assembly:System.Reflection.AssemblyProduct("A1Filament")]
[assembly:System.Reflection.AssemblyVersion("1.0.0.0")]
static class Locale
{
    static string Setting = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                         "A1Filament", "language.txt");
    public static bool English = File.Exists(Setting) ? File.ReadAllText(Setting).Trim() == "en"
                                                      : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "ru";
    public static void Apply(bool en, bool persist)
    {
        if (persist)
            File.WriteAllText(Setting, en ? "en" : "ru");
        English = en;
        var culture = CultureInfo.GetCultureInfo(en ? "en-US" : "ru-RU");
        System.Threading.Thread.CurrentThread.CurrentCulture = culture;
        System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
    }
    static readonly Dictionary<string, string> strings = new Dictionary<string, string> {
        { "Проверить", "Review" },
        { "Прервано", "Cancelled" },
        { "Печатается", "Printing" },
        { "Нет завершения", "Not finished" },
        { "Учтено", "Recorded" },
        { "В истории отсутствует номер задания.", "Missing job ID in print history." },
        { "Библиотека", "Library" },
        { "Запрос кода", "Request code" },
        { "Вход", "Sign in" },
        { "Список принтеров", "Printers" },
        { "История печати", "Print history" },
        { "Слишком много запросов. Подождите перед повтором.", "Too many requests. Please wait before retrying." },
        { "Проверьте код из последнего письма и срок его действия.",
          "Check the code in the latest email and its expiry time." },
        { "Сеанс истёк. Нажмите «Выйти» и войдите заново.", "Session expired. Sign out and sign in again." },
        { "Запрос отклонён Bambu Cloud.", "Bambu Cloud declined the request." },
        { "Ответ без подтверждения. Если письмо пришло, введите код.",
          "No confirmation. Enter the code if you received an email." },
        { "Не удалось прочитать ответ Bambu Cloud.", "Could not read the Bambu Cloud response." },
        { "Не найден единственный принтер Bambu lab A1 в аккаунте.",
          "Could not identify a unique Bambu Lab A1 on this account." },
        { "Изменился формат истории Bambu.", "Unexpected Bambu history format." },
        { "Облако вернуло неполную историю. Повторите позже.", "Incomplete history. Try again later." },
        { "Bambu повторил страницу истории. Полный пересчёт не выполнен.",
          "Bambu returned a duplicate page. The full refresh was interrupted." },
        { "Не удалось прочитать список катушек.", "Could not read the spool list." },
        { "Повтор в списке катушек.", "Duplicate spool in library." },
        { "Сначала проверьте неподтверждённую запись в Studio.", "Check the unconfirmed update in Studio first." },
        { "Studio • только чтение. Автопроверка каждые 5 минут.", "Studio • Read only. Checking every 5 minutes." },
        { "Запись не подтверждена. Проверьте ", "Update unconfirmed. Check " },
        { " в Studio. Повторная запись остановлена.", " in Studio. Further updates paused." },
        { "неполные данные", "incomplete data" },
        { " • нет слота", " • missing slot" },
        { " • другая катушка", " • different spool" },
        { " • проверьте остаток и слот", " • check weight and slot" },
        { "Studio • проверьте запись ", "Studio • Check " },
        { ". Повторное списание остановлено.", ". Further deductions paused." },
        { "Studio • пропущено: ", "Studio • Skipped: " },
        { "Автосписание в Bambu Studio включено. Проверка каждые 5 минут.",
          "Automatic updates to Bambu Studio enabled. Checking every 5 minutes." },
        { "Недопустимый вес.", "Invalid weight." },
        { "Studio • автосписание выключено.", "Studio • Automatic updates off." },
        { "Принять текущие остатки Bambu Studio за основу? Будут списываться только печати, начатые после включения. " +
          "Пропущенные задания не пересчитываются.",
          "Use current Studio weights as the baseline? Only prints started after enabling updates will count. " +
          "Earlier jobs will be skipped." },
        { "Автосписание в Bambu Studio", "Update Bambu Studio automatically" },
        { "Белый", "White" },
        { "Чёрный", "Black" },
        { "Зелёный", "Green" },
        { "Жёлтый", "Yellow" },
        { "Списано", "Deducted" },
        { "Частично", "Partial" },
        { "До включения", "Before tracking" },
        { "Не списано", "Not deducted" },
        { "Запись выкл.", "Updates off" },
        { "Нет номера аккаунта.", "Missing account ID." },
        { "Подписка отклонена.", "Subscription denied." },
        { "План ", "Planned " },
        { " г", " g" },
        { "Загрузка данных", "Loading data" },
        { "Доступен только план", "Plan only" },
        { "Оценка по слоям", "Layer estimate" },
        { "слой ", "layer " },
        { "проверьте слоты AMS", "check AMS slots" },
        { "план ", "planned " },
        { "расход ≈ ", "used ≈ " },
        { " из ", " of " },
        { "    •    осталось ≈ ", "    •    left ≈ " },
        { "Пауза", "Paused" },
        { "Печать", "Printing" },
        { "Для отслеживания печати войдите в Bambu Lab.", "Sign in to Bambu Lab to track a print." },
        { "Печать остановлена или завершена. Ожидаем итог в истории.",
          "Print ended. Waiting for the final status in history." },
        { "Нет активной печати", "No active print" },
        { "Нет свежих данных принтера. Оценка приостановлена.", "Printer data is stale. Estimates paused." },
        { "Ожидаем данные о текущей печати…", "Waiting for printer data…" },
        { "Нет связи с принтером. Повторное подключение через минуту.", "Printer disconnected. Retrying in a minute." },
        { "Отключить запись", "Disable updates" },
        { "Включить запись", "Enable updates" },
        { " с ", " since " },
        { " г     •     Заданий  ", " g     •     Jobs  " },
        { "     •     Проверить  ", "     •     Review  " },
        { "История  ", "History  " },
        { "История ещё не загружена", "History not loaded yet" },
        { "Связь с Bambu Cloud…", "Connecting to Bambu Cloud…" },
        { "Ошибка • ", "Error • " },
        { "Учёт филамента", "Filament usage" },
        { "Сначала войдите по почте Bambu Lab.", "Sign in with your Bambu Lab email first." },
        { "Укажите почту и, для входа, код из письма.", "Enter your email and the verification code to sign in." },
        { "Введите код из письма Bambu Lab в поле «Код».", "Enter the code from the Bambu Lab email." },
        { "Вход не подтверждён.", "Sign-in not confirmed." },
        { "Филамент   /   Bambu Lab A1     •     AMS Lite", "A1Filament   /   Bambu Lab A1     •     AMS Lite" },
        { "Расход филамента    /    Bambu Lab A1", "Filament usage    /    Bambu Lab A1" },
        { "Почта Bambu Lab", "Bambu Lab email" },
        { "Получить код", "Send code" },
        { "Код", "Code" },
        { "Войти и пересчитать", "Sign in and sync" },
        { "Запуск с Windows", "Start with Windows" },
        { "Запись Studio", "Studio updates" },
        { "Обновить", "Refresh" },
        { "Вся история", "Full history" },
        { "В трей", "To tray" },
        { "Выйти", "Sign out" },
        { "Сеанс завершён. Журнал остался на компьютере.", "Signed out. Your local history is preserved." },
        { "Войдите для загрузки истории. Код отправляется только Bambu Lab. Остатки загрузятся из библиотеки Bambu " +
          "Studio.",
          "Sign in to load your history and Studio inventory. The verification code goes only to Bambu Lab." },
        { "Материал и цвет", "Material and color" },
        { "Studio, г", "Studio, g" },
        { "Списано, г", "Deducted, g" },
        { "Сейчас / план, г", "Used / plan, g" },
        { "Осталось ≈, г", "Left ≈, g" },
        { "Слот", "Slot" },
        { "▶ Активная катушка     •     «Сейчас» и «Осталось» — оценки. Списание в Studio после завершения печати.",
          "▶ Active spool     •     Usage and remaining weight are estimates. Studio updates after a successful " +
          "print." },
        { "Начало", "Started" },
        { "Модель", "Model" },
        { "Статус", "Status" },
        { "План, г", "Plan, g" },
        { "Списано в Studio", "Deducted in Studio" },
        { "Филамент • Bambu Lab A1", "A1Filament • Bambu Lab A1" },
        { "Открыть", "Open" },
        { "Завершить", "Exit" },
        { "Филамент", "A1Filament" },
        { "Учёт продолжается в трее.", "Tracking continues in the system tray." },
        { "Учёт уже работает. Откройте окно двойным щелчком по значку в трее.",
          "A1Filament is already running. Double-click its tray icon to open it." }
    };
    static readonly string[] fragments = strings.Keys.OrderByDescending(t => t.Length).ToArray();
    public static string T(string s)
    {
        if (!English || String.IsNullOrEmpty(s))
            return s;
        string exact;
        if (strings.TryGetValue(s, out exact))
            return exact;
        foreach (var k in fragments)
            if (s.Contains(k))
                s = s.Replace(k, strings[k]);
        return s;
    }
}
class Reel
{
    public string id, key, slot, name, device;
    public decimal weight, capacity;
}
class Entry
{
    public string task, id, key;
    public decimal before, after, fraction;
    public bool confirmed;
}
class Library
{
    public bool enabled;
    public string since = "";
    public int periodIndex { get; set; }
    public IEnumerable<Entry> Period()
    {
        return changes.Skip(periodIndex);
    }
    public List<Reel> live = new List<Reel>();
    public List<Reel> basis = new List<Reel>();
    public List<Entry> changes = new List<Entry>();
    public string message = "";
}

class ToolUse
{
    public string key, slot;
    public decimal grams;
}
class Job
{
    public string model, profile;
    public int plate;
    public Dictionary<string, ToolUse> tools = new Dictionary<string, ToolUse>();
    public Job plan { get; set; }
    public string start;
    public Dictionary<string, string> slots = new Dictionary<string, string>();
    public string name, time, status;
    public decimal total;
    public Dictionary<string, decimal> used = new Dictionary<string, decimal>();
    public bool manual { get; set; }
}
class DB
{
    public Library cloud = new Library();
    public string printer = "", last = "";
    public bool full;
    public Dictionary<string, Job> jobs = new Dictionary<string, Job>();
}
class Tracker : Form
{
    static JavaScriptSerializer Json()
    {
        return new JavaScriptSerializer { MaxJsonLength = 64000000 };
    }
    static string S(D d, string k)
    {
        object v;
        return d.TryGetValue(k, out v) ? Convert.ToString(v, CultureInfo.InvariantCulture).Trim() : "";
    }
    static decimal Num(string s)
    {
        decimal n;
        return decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out n) ? n : 0;
    }
    static D[] Rows(D d, string k)
    {
        object o;
        return d.TryGetValue(k, out o) && o is object[] ? ((object[])o).OfType<D>().ToArray() : new D[0];
    }
    static string Key(D m)
    {
        string mat = S(m, "targetFilamentType");
        if (mat == "")
            mat = S(m, "filamentType");
        mat = mat.ToUpperInvariant();
        if (mat.StartsWith("PETG "))
            mat = "PETG";
        if (mat.StartsWith("PLA "))
            mat = "PLA";
        string rgb = S(m, "targetColor").TrimStart('#').ToUpperInvariant();
        if (mat == "" || !(rgb.Length == 6 || rgb.Length == 8) || !rgb.All(Uri.IsHexDigit) || rgb.EndsWith("00000000"))
            return "";
        return mat + " #" + rgb.Substring(0, 6);
    }
    public static Job Parse(D d)
    {
        DateTime t;
        var j =
            new Job { name = S(d, "title"),
                      time = DateTime.TryParse(S(d, "startTime"), out t) ? t.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                                                                         : S(d, "startTime"),
                      total = Num(S(d, "weight")), status = "Проверить" };
        DateTimeOffset started;
        if (DateTimeOffset.TryParse(S(d, "startTime"), out started))
            j.start = started.UtcDateTime.ToString("s");
        var st = S(d, "status").ToLowerInvariant();
        if (st != "2" && st != "completed" && st != "success" && st != "finished")
        {
            j.status = (st == "3" || st == "failed" || st == "cancelled") ? "Прервано"
                       : st == "4"                                        ? "Печатается"
                                                                          : "Нет завершения";
            return j;
        }
        var rows = Rows(d, "amsDetailMapping");
        var u = new Dictionary<string, decimal>();
        foreach (var m in rows)
        {
            var key = Key(m);
            var g = Num(S(m, "weight"));
            if (g == 0 && rows.Length == 1)
                g = j.total;
            if (g <= 0 || key == "")
                return j;
            string slot = S(m, "ams");
            if (!new[] { "0", "1", "2", "3" }.Contains(slot) || S(m, "amsId") != "" && S(m, "amsId") != "0" ||
                S(d, "useAms") == "False" || j.slots.ContainsKey(key) && j.slots[key] != slot)
                slot = "";
            j.slots[key] = slot;
            if (!u.ContainsKey(key))
                u[key] = 0;
            u[key] += g;
        }
        var sum = u.Values.Sum();
        if (sum <= 0 || j.total > 0 && Math.Abs(sum - j.total) > Math.Max(0.25m, j.total * .02m))
            return j;
        j.used = u;
        j.status = "Учтено";
        j.total = sum;
        return j;
    }
    public static void Merge(DB b, D d)
    {
        string id = S(d, "id");
        if (id == "")
            throw new Exception("В истории отсутствует номер задания.");
        if (b.jobs.ContainsKey(id) && b.jobs[id].manual)
            return;
        var j = Parse(d);
        b.jobs[id] = j;
        if (j.status == "Печатается")
        {
            var estimate = new D(d);
            estimate["status"] = 2;
            j.plan = Parse(estimate);
            if (j.total <= 0)
                j.total = j.plan.total;
            j.profile = S(d, "profileId");
            j.model = S(d, "modelId");
            j.plate = (int)Num(S(d, "plateIndex"));
            var mapping = d.ContainsKey("amsMapping") ? d["amsMapping"] as object[] : null;
            var rows = Rows(d, "amsDetailMapping");
            if (mapping != null && j.plan.status == "Учтено" && S(d, "useAms") != "False")
            {
                for (int i = 0; i < mapping.Length; i++)
                {
                    string slot = Convert.ToString(mapping[i]);
                    if (!new[] { "0", "1", "2", "3" }.Contains(slot))
                        continue;
                    var arr =
                        rows.Where(m => S(m, "ams") == slot && (S(m, "amsId") == "" || S(m, "amsId") == "0")).ToArray();
                    if (arr.Length != 1 || mapping.Count(x => Convert.ToString(x) == slot) != 1)
                        continue;
                    j.tools[i.ToString()] =
                        new ToolUse { slot = slot, key = Key(arr[0]),
                                      grams = rows.Length == 1 ? j.total : Num(S(arr[0], "weight")) };
                }
                if (j.tools.Count != rows.Length)
                    j.tools.Clear();
            }
        }
    }
    public static decimal Used(DB b, string key)
    {
        return b.jobs.Values.Where(j => j.used.ContainsKey(key)).Sum(j => j.used[key]);
    }
    static string dir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "A1Filament");
    static string file = Path.Combine(dir, "ledger.json"), auth = Path.Combine(dir, "session.bin");
    static void Save(DB b)
    {
        File.WriteAllText(file + ".tmp", Json().Serialize(b), Encoding.UTF8);
        if (File.Exists(file))
            File.Replace(file + ".tmp", file, file + ".bak");
        else
            File.Move(file + ".tmp", file);
    }
    static D Api(string path, string token = "", object body = null)
    {
        var r = (HttpWebRequest)WebRequest.Create("https://api.bambulab.com/v1/" + path);
        r.Timeout = 25000;
        r.ReadWriteTimeout = 25000;
        r.AllowAutoRedirect = false;
        r.UserAgent = "A1Filament/1.0.0";
        r.Accept = "application/json";
        r.ContentType = "application/json";
        r.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        r.Headers["X-BBL-Client-Name"] = "A1Filament";
        r.Headers["X-BBL-Client-Type"] = "homeautomation";
        r.Headers["X-BBL-Client-Version"] = "01.00.00.00";
        r.Headers["X-BBL-Language"] = "en-US";
        r.Headers["X-BBL-OS-Type"] = "windows";
        if (token != "")
            r.Headers["Authorization"] = "Bearer " + token;
        if (body != null)
        {
            r.Method = path == Catalog ? "PUT" : "POST";
            var data = Encoding.UTF8.GetBytes(Json().Serialize(body));
            using (var os = r.GetRequestStream()) os.Write(data, 0, data.Length);
        }
        try
        {
            using (var response = (HttpWebResponse)r.GetResponse()) using (
                var sr = new StreamReader(response.GetResponseStream())) return Decode(path, (int)response.StatusCode,
                                                                                       sr.ReadToEnd());
        }
        catch (WebException ex)
        {
            using (var resp = ex.Response as HttpWebResponse)
            {
                if (resp == null)
                    throw;
                return Decode(path, (int)resp.StatusCode, "");
            }
        }
    }
    public static D Decode(string path, int status, string raw)
    {
        bool mail = path == "user-service/user/sendemail/code", loginRequest = path == "user-service/user/login";
        var stage = (path.StartsWith(Catalog) ? "Библиотека"
                     : mail                   ? "Запрос кода"
                     : loginRequest           ? "Вход"
                     : path.Contains("bind")  ? "Список принтеров"
                                              : "История печати") +
                    " • HTTP " + status + " • ";
        if (status < 200 || status >= 300)
            throw new Exception(
                stage + (status == 429                   ? "Слишком много запросов. Подождите перед повтором."
                         : loginRequest && status == 400 ? "Проверьте код из последнего письма и срок его действия."
                         : !mail && !loginRequest && status == 401 ? "Сеанс истёк. Нажмите «Выйти» и войдите заново."
                                                                   : "Запрос отклонён Bambu Cloud."));
        raw = raw.Trim();
        if (path == Catalog && raw == "")
            return new D();
        if (mail && (raw == "" || raw == "true" || raw == "null" || raw == "0" || raw == "1" || raw == "200" ||
                     raw == "\"success\"" || raw == "\"ok\"" || raw == "\"\""))
            return new D();
        D obj = null;
        try
        {
            obj = Json().DeserializeObject(raw) as D;
        }
        catch (ArgumentException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        if (obj == null)
            throw new Exception(stage + (mail ? "Ответ без подтверждения. Если письмо пришло, введите код."
                                              : "Не удалось прочитать ответ Bambu Cloud."));
        if (S(obj, "success").Equals("false", StringComparison.OrdinalIgnoreCase) ||
            S(obj, "code") != "" && S(obj, "code") != "0" && S(obj, "code") != "200")
            throw new Exception(stage + "Bambu Cloud • " + S(obj, "code") + " " + S(obj, "message"));
        return obj;
    }
    static string Token()
    {
        return Encoding.UTF8.GetString(
            ProtectedData.Unprotect(File.ReadAllBytes(auth), null, DataProtectionScope.CurrentUser));
    }
    static DB Fetch(DB old, bool all)
    {
        var b = Json().Deserialize<DB>(Json().Serialize(old));
        var token = Token();
        if (b.printer == "")
        {
            var list = Rows(Api("iot-service/api/user/bind", token), "devices");
            var a = list.Where(x => S(x, "name").Equals("Bambu lab A1", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (a.Length == 0)
                a = list.Where(x => S(x, "dev_product_name") == "A1" || S(x, "dev_model_name") == "N2S").ToArray();
            if (a.Length != 1 || S(a[0], "dev_id") == "")
                throw new Exception("Не найден единственный принтер Bambu lab A1 в аккаунте.");
            b.printer = S(a[0], "dev_id");
        }
        string cursor = "";
        var seen = new HashSet<string>();
        int total = 0;
        for (;;)
        {
            var page = Api("user-service/my/tasks?limit=50&deviceId=" + Uri.EscapeDataString(b.printer) +
                               (cursor == "" ? "" : "&after=" + Uri.EscapeDataString(cursor)),
                           token);
            var rows = Rows(page, "hits");
            if (rows.Length == 0)
                rows = Rows(page, "tasks");
            if (!(page.ContainsKey("hits") && page["hits"] is object[]) &&
                !(page.ContainsKey("tasks") && page["tasks"] is object[]))
                throw new Exception("Изменился формат истории Bambu.");
            if (cursor == "")
                total = (int)Num(S(page, "total"));
            int n = seen.Count;
            bool known = false;
            foreach (var d in rows)
            {
                var id = S(d, "id");
                if (!seen.Add(id))
                    continue;
                if (S(d, "deviceId") != "" && S(d, "deviceId") != b.printer)
                    continue;
                if (old.jobs.ContainsKey(id) && old.jobs[id].status == "Учтено")
                    known = true;
                Merge(b, d);
            }
            if (!all && old.full && known &&
                !old.jobs.Any(x => (x.Value.status == "Нет завершения" || x.Value.status == "Печатается") &&
                                   !seen.Contains(x.Key)))
                break;
            if (total > 0 && seen.Count >= total)
                break;
            if (rows.Length == 0)
            {
                if (total > seen.Count)
                    throw new Exception("Облако вернуло неполную историю. Повторите позже.");
                break;
            }
            if (n == seen.Count)
                throw new Exception("Bambu повторил страницу истории. Полный пересчёт не выполнен.");
            cursor = S(rows.Last(), "id");
            System.Threading.Thread.Sleep(400);
        }
        b.full = true;
        b.last = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        Save(b);
        RefreshCloud(b, token);
        return b;
    }
    const string Catalog = "design-user-service/my/filament/v2";
    static List<Reel> ReadCloud(string token)
    {
        var result = new List<Reel>();
        for (int i = 0;;)
        {
            var p = Api(Catalog + "?offset=" + i + "&limit=50", token);
            if (!p.ContainsKey("hits") || !(p["hits"] is object[]))
                throw new Exception("Не удалось прочитать список катушек.");
            var rows = Rows(p, "hits");
            foreach (var d in rows)
            {
                var color = S(d, "color").ToUpperInvariant().TrimStart('#');
                if (color.Length < 6)
                    continue;
                var reel =
                    new Reel { id = S(d, "id"),
                               name = S(d, "filamentName"),
                               device = S(d, "devId"),
                               key = S(d, "filamentType").ToUpperInvariant() + " #" + color.Substring(0, 6),
                               weight = Num(S(d, "netWeight")),
                               capacity = Num(S(d, "totalNetWeight")),
                               slot = S(d, "inPrinter") == "True" && S(d, "amsId") == "0" ? S(d, "slotId") : "" };
                if (result.Any(z => z.id == reel.id))
                    throw new Exception("Повтор в списке катушек.");
                result.Add(reel);
            }
            if (rows.Length < 50)
                return result;
            i += rows.Length;
        }
    }
    static void StartCloud(DB b, string from)
    {
        var c = b.cloud;
        if (c.changes.Any(e => !e.confirmed))
            throw new Exception("Сначала проверьте неподтверждённую запись в Studio.");
        c.periodIndex = c.changes.Count;
        c.since = from;
        c.basis = Json().Deserialize<List<Reel>>(Json().Serialize(c.live));
        c.enabled = true;
        c.message = "";
    }
    static bool Fits(Reel r, Reel original, string printer, string slot)
    {
        return r != null && original != null && r.id == original.id && r.name == original.name &&
               r.key == original.key && r.device == printer && r.slot == slot && slot != "" &&
               r.capacity == original.capacity && r.weight >= 0 && r.weight <= r.capacity;
    }
    static string Reconcile(DB b, Func<List<Reel>> read, Action<Reel, decimal> write, Action<DB> save)
    {
        var c = b.cloud;
        c.live = read();
        if (!c.enabled)
            return "Studio • только чтение. Автопроверка каждые 5 минут.";
        foreach (var x in c.changes.Where(x => !x.confirmed))
        {
            var check = c.live.SingleOrDefault(r => r.id == x.id);
            if (check == null || check.weight != x.after)
                return "Запись не подтверждена. Проверьте " + x.key + " в Studio. Повторная запись остановлена.";
            x.confirmed = true;
            save(b);
        }
        var warnings = new HashSet<string>();
        foreach (var pair in b.jobs.OrderBy(x => x.Value.start))
        {
            var j = pair.Value;
            if (j.manual || string.IsNullOrEmpty(j.start) || String.CompareOrdinal(j.start, c.since) < 0)
                continue;
            if (j.status == "Проверить")
            {
                warnings.Add("неполные данные");
                continue;
            }
            if (j.status != "Учтено")
                continue;
            foreach (var item in j.used)
            {
                string k = item.Key, slot;
                if (c.changes.Any(e => e.task == pair.Key && e.key == k))
                    continue;
                if (!j.slots.TryGetValue(k, out slot) || slot == "" || item.Value <= 0)
                {
                    warnings.Add(k + " • нет слота");
                    continue;
                }
                var targets = c.basis.Where(r => r.key == k && r.device == b.printer && r.slot == slot).ToList();
                if (targets.Count != 1)
                {
                    warnings.Add(k + " • другая катушка");
                    continue;
                }
                var orig = targets[0];
                var prev = c.Period().LastOrDefault(e => e.id == orig.id);
                var expected = prev == null ? orig.weight : prev.after;
                var delta = item.Value + (prev == null ? 0 : prev.fraction);
                var grams = Math.Max(0m, Math.Round(delta, 0, MidpointRounding.AwayFromZero));
                c.live = read();
                var rNow = c.live.SingleOrDefault(z => z.id == orig.id);
                if (!Fits(rNow, orig, b.printer, slot) || rNow.weight != expected || expected < grams ||
                    rNow.name == "" || expected <= 0)
                {
                    warnings.Add(k + " • проверьте остаток и слот");
                    continue;
                }
                var tx = new Entry {
                    task = pair.Key,         id = orig.id, key = k, before = expected, after = expected - grams,
                    fraction = delta - grams
                };
                c.changes.Add(tx);
                save(b);
                if (grams != 0)
                {
                    write(rNow, tx.after);
                    c.live = read();
                    var check = c.live.SingleOrDefault(z => z.id == orig.id);
                    if (!Fits(check, orig, b.printer, slot) || check.weight != tx.after)
                        return "Studio • проверьте запись " + k + ". Повторное списание остановлено.";
                }
                tx.confirmed = true;
                save(b);
            }
        }
        if (warnings.Count > 0)
            return "Studio • пропущено: " + string.Join(", ", warnings);
        return "Автосписание в Bambu Studio включено. Проверка каждые 5 минут.";
    }
    static void WriteWeight(string token, Reel r, decimal weight)
    {
        if (weight < 0 || weight >= r.weight || weight != Math.Truncate(weight) || r.name == "" || r.slot == "")
            throw new Exception("Недопустимый вес.");
        Api(Catalog, token, new { id = long.Parse(r.id), filamentName = r.name, netWeight = (int)weight });
    }
    static void RefreshCloud(DB b, string token)
    {
        try
        {
            b.cloud.message = Reconcile(b, () => ReadCloud(token), (r, g) => WriteWeight(token, r, g), Save);
        }
        catch (Exception ex)
        {
            b.cloud.message = "Studio • " + ex.Message;
        }
        Save(b);
    }
    void ToggleCloud()
    {
        if (busy || !File.Exists(auth))
            return;
        if (db.cloud.enabled)
        {
            db.cloud.enabled = false;
            db.cloud.message = "Studio • автосписание выключено.";
            Save(db);
            Draw();
            Notice = db.cloud.message;
            return;
        }
        if (MessageBox.Show(Locale.T("Принять текущие остатки Bambu Studio за основу? Будут списываться только " +
                                     "печати, начатые после включения. Пропущенные задания не пересчитываются."),
                            Locale.T("Автосписание в Bambu Studio"), MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
        Run(() =>
            {
                var token = Token();
                db.cloud.live = ReadCloud(token);
                StartCloud(db, DateTime.UtcNow.ToString("s"));
                Save(db);
                db = Fetch(db, true);
                return db.cloud.message;
            });
    }
    Button toggle;

    DB db;
    bool busy, quit;
    Label note = new Label(), summary = new Label();
    TextBox email = new TextBox(), code = new TextBox();
    FlowLayoutPanel login = new FlowLayoutPanel(), bar = new FlowLayoutPanel();
    DataGridView stock = new DataGridView(), jobs = new DataGridView();
    NotifyIcon tray = new NotifyIcon();
    Timer timer = new Timer { Interval = 300000 };
    static Color green = Color.FromArgb(0, 111, 85);
    static Button B(string title, Action act)
    {
        var b = new Button { AutoSize = true,
                             Text = title,
                             BackColor = green,
                             ForeColor = Color.White,
                             FlatStyle = FlatStyle.Flat,
                             Height = 34,
                             Padding = new Padding(6, 1, 6, 1) };
        b.Click += (o, e) => act();
        return b;
    }
    static Label L(string t)
    {
        return new Label { Text = t, AutoSize = true, Margin = new Padding(6, 9, 4, 0) };
    }
    static void Grid(DataGridView g, string[] names, int[] widths)
    {
        g.Dock = DockStyle.Fill;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.RowHeadersVisible = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowTemplate.Height = 30;
        g.ColumnHeadersHeight = 32;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.WhiteSmoke;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(206, 241, 232);
        g.DefaultCellStyle.SelectionForeColor = Color.Black;
        for (int i = 0; i < names.Length; i++)
        {
            g.Columns.Add("c" + i, names[i]);
            g.Columns[i].Width = widths[i];
            if (widths[i] == 0 || widths[i] == 5)
                g.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }
    static string Shade(string k)
    {
        string s = k.EndsWith("#FFFFFF")   ? "Белый"
                   : k.EndsWith("#000000") ? "Чёрный"
                   : k.EndsWith("#18C241") ? "Зелёный"
                   : k.EndsWith("#F6DA5A") ? "Жёлтый"
                                           : "";
        return (Locale.T(s) + " " + k).Trim();
    }
    static string JobStatus(Job j, Library c, List<Entry> entries)
    {
        if (entries.Any(e => !e.confirmed))
            return "Проверить";
        if (entries.Count > 0)
            return entries.Count == j.used.Count ? "Списано" : "Частично";
        if (j.status != "Учтено")
            return j.status;
        if (string.IsNullOrEmpty(c.since) || String.CompareOrdinal(j.start, c.since) < 0)
            return "До включения";
        return c.enabled ? "Не списано" : "Запись выкл.";
    }
    static async Task<MQTTnet.Client.IMqttClient> Listen(string printer, Action<D> receive)
    {
        var token = Token();
        var uid = S(Api("design-user-service/my/preference", token), "uid");
        if (uid == "" || !uid.All(Char.IsDigit))
            throw new Exception("Нет номера аккаунта.");
        var client = new MQTTnet.MqttFactory().CreateMqttClient();
        try
        {
            client.ApplicationMessageReceivedAsync += e =>
            {
                try
                {
                    var segment = e.ApplicationMessage.PayloadSegment;
                    var msg = Json().DeserializeObject(
                        Encoding.UTF8.GetString(segment.Array, segment.Offset, segment.Count)) as D;
                    if (msg != null && msg.ContainsKey("print") && msg["print"] is D)
                        receive((D)msg["print"]);
                }
                catch (Exception)
                {
                }
                return Task.FromResult(0);
            };
            var options =
                new MQTTnet.Client.MqttClientOptionsBuilder()
                    .WithTcpServer("us.mqtt.bambulab.com", 8883)
                    .WithTlsOptions(t => t.UseTls().WithSslProtocols(System.Security.Authentication.SslProtocols.Tls12))
                    .WithClientId("A1F" + Guid.NewGuid().ToString("N").Substring(0, 18))
                    .WithCredentials("u_" + uid, token)
                    .WithCleanSession()
                    .Build();
            await client.ConnectAsync(options, System.Threading.CancellationToken.None);
            var sub =
                await client.SubscribeAsync(new MQTTnet.Client.MqttClientSubscribeOptionsBuilder()
                                                .WithTopicFilter(f => f.WithTopic("device/" + printer + "/report"))
                                                .Build(),
                                            System.Threading.CancellationToken.None);
            if (sub.Items.Any(i => (int)i.ResultCode >= 128))
                throw new Exception("Подписка отклонена.");
            var request =
                new MQTTnet.MqttApplicationMessageBuilder()
                    .WithTopic("device/" + printer + "/request")
                    .WithPayload(Json().Serialize(
                        new { pushing = new { sequence_id = "0", command = "pushall", version = 1, push_target = 1 } }))
                    .Build();
            await client.PublishAsync(request, System.Threading.CancellationToken.None);
            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }
    class Slice
    {
        public int layer, pct, tool;
        public decimal extrusion;
    }
    class Curve
    {
        public List<Slice> bins = new List<Slice>();
        public bool file;
        public decimal Ratio(int tool, int layer, int pct, int active)
        {
            decimal total = 0, used = 0;
            foreach (var part in bins)
            {
                if (part.tool != tool)
                    continue;
                total += part.extrusion;
                if (part.layer < layer || part.layer == layer && file && part.pct < pct)
                    used += part.extrusion;
                else if (part.layer == layer && (file ? part.pct == pct : true))
                {
                    if (file)
                        used += part.extrusion * 0.5m;
                    else if (tool == active)
                        used += part.extrusion * 0.5m;
                }
            }
            return total == 0 ? 0 : used / total;
        }
    }
    static bool Matches(Job j, IDictionary<int, decimal> weights)
    {
        if (j.tools == null || j.tools.Count < 2)
            return false;
        return j.tools.All(t => weights.ContainsKey(int.Parse(t.Key)) &&
                                Math.Abs(weights[int.Parse(t.Key)] - t.Value.grams) <= 0.06m) &&
               weights.All(x => x.Value == 0 || j.tools.ContainsKey(x.Key.ToString()));
    }
    static Curve DecodeCurve(Job j, D root, int layers)
    {
        if (root == null || !root.ContainsKey("weights") || !root.ContainsKey("bins"))
            return null;
        var weights =
            ((D)root["weights"])
                .ToDictionary(x => int.Parse(x.Key), x => Num(Convert.ToString(x.Value, CultureInfo.InvariantCulture)));
        if (!Matches(j, weights))
            return null;
        var c = new Curve { file = true };
        foreach (object[] a in (object[])root["bins"])
        {
            var z =
                new Slice { layer = Convert.ToInt32(a[0]), pct = Convert.ToInt32(a[1]), tool = Convert.ToInt32(a[2]),
                            extrusion = Convert.ToDecimal(a[3], CultureInfo.InvariantCulture) };
            if (z.layer < 1 || z.layer > layers || z.pct < 0 || z.pct > 100 ||
                !j.tools.ContainsKey(z.tool.ToString()) || z.extrusion <= 0)
                return null;
            c.bins.Add(z);
        }
        return j.tools.Keys.All(i => c.bins.Any(x => x.tool == int.Parse(i))) ? c : null;
    }
    static Curve CloudCurve(Job j, int count)
    {
        if (string.IsNullOrEmpty(j.profile) || !j.profile.All(char.IsDigit) || count <= 0 || count > 20000)
            return null;
        var info =
            Api("iot-service/api/user/profile/" + j.profile + "?model_id=" + Uri.EscapeDataString(j.model), Token());
        var plate = Rows((D)info["context"], "plates").Single(x => S(x, "index") == j.plate.ToString());
        var weights = Rows(plate, "filaments").ToDictionary(x => int.Parse(S(x, "id")) - 1, x => Num(S(x, "used_g")));
        if (!Matches(j, weights))
            return null;
        var c = new Curve();
        foreach (var group in Rows(plate, "layer_filament_lists"))
        {
            var tools = System.Text.RegularExpressions.Regex.Matches(S(group, "filament_list"), @"\d+")
                            .Cast<System.Text.RegularExpressions.Match>()
                            .Select(m => int.Parse(m.Value))
                            .Distinct()
                            .ToArray();
            var ranges = System.Text.RegularExpressions.Regex.Matches(S(group, "layer_ranges"), @"\d+")
                             .Cast<System.Text.RegularExpressions.Match>()
                             .Select(m => int.Parse(m.Value))
                             .ToArray();
            for (int i = 0; i < ranges.Length; i += 2)
            {
                if (ranges[i + 1] >= count || ranges[i + 1] < ranges[i])
                    return null;
                for (int layer = ranges[i] + 1; layer <= ranges[i + 1] + 1; layer++)
                    foreach (int t in tools)
                    {
                        if (!j.tools.ContainsKey(t.ToString()) || c.bins.Count > 80000)
                            return null;
                        c.bins.Add(new Slice { layer = layer, tool = t, extrusion = 1 });
                    }
            }
        }
        return c.bins.Select(x => x.layer).Distinct().Count() == count &&
                       j.tools.Keys.All(i => c.bins.Any(x => x.tool == int.Parse(i)))
                   ? c
                   : null;
    }
    static Curve FromCard(Job j, int count, string ip, string filename, string printer)
    {
        string python = FindPython();
        if (!File.Exists(python) || string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(filename) || count < 1)
            return null;
        var device = Rows(Api("iot-service/api/user/bind", Token()), "devices").Single(x => S(x, "dev_id") == printer);
        string key = S(device, "dev_access_code");
        if (key == "")
            return null;
        var psi = new System.Diagnostics.ProcessStartInfo(
            python, "-I -c \"import sys;exec(bytes.fromhex(sys.stdin.buffer.readline().decode()))\"") {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using (var p = System.Diagnostics.Process.Start(psi))
        {
            try
            {
                using (var st = typeof(Tracker).Assembly.GetManifestResourceStream("layers.py")) using (
                    var m = new MemoryStream())
                {
                    st.CopyTo(m);
                    var input = BitConverter.ToString(m.ToArray()).Replace("-", "") + "\n" +
                                Json().Serialize(new { ip = ip, serial = printer, access = key, name = filename,
                                                       plate = j.plate, layers = count }) +
                                "\n";
                    var bytes = Encoding.UTF8.GetBytes(input);
                    p.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
                    p.StandardInput.BaseStream.Close();
                }
                var output = p.StandardOutput.ReadToEndAsync();
                var errors = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(95000) || p.ExitCode != 0 || !output.Wait(2000))
                    return null;
                return DecodeCurve(j, Json().DeserializeObject(output.Result) as D, count);
            }
            finally
            {
                if (!p.HasExited)
                    p.Kill();
            }
        }
    }
    string host = "", filename = "", loaded = "";
    int layer = 0, layers = 0, activeSlot = -1;
    Curve curve;
    bool loading;
    Dictionary<string, decimal> lastAmounts = new Dictionary<string, decimal>();
    void ResetColors()
    {
        activeSlot = -1;
        layer = layers = 0;
        filename = loaded = "";
        curve = null;
        lastAmounts.Clear();
    }
    void UpdateStatus(D msg)
    {
        int n;
        if (int.TryParse(S(msg, "layer_num"), out n))
            layer = n;
        if (int.TryParse(S(msg, "total_layer_num"), out n))
            layers = n;
        if (S(msg, "gcode_file") != "")
            filename = S(msg, "gcode_file");
        if (msg.ContainsKey("ams") && msg["ams"] is D && int.TryParse(S((D)msg["ams"], "tray_now"), out n))
            activeSlot = n >= 0 && n < 4 ? n : -1;
        if (msg.ContainsKey("net") && msg["net"] is D)
        {
            var net = Rows((D)msg["net"], "info").FirstOrDefault();
            uint ip;
            if (net != null && uint.TryParse(S(net, "ip"), out ip))
                host = new IPAddress(BitConverter.GetBytes(ip)).ToString();
        }
    }
    async void LoadCurve(Job j)
    {
        if (loading || loaded == current || layers <= 0 || j.tools == null || j.tools.Count < 2)
            return;
        loading = true;
        var id = current;
        int g = generation, count = layers;
        var ip = host;
        var name = filename;
        var printer = db.printer;
        try
        {
            var byLayer = await Task.Run(() =>
                                         {
                                             try
                                             {
                                                 return CloudCurve(j, count);
                                             }
                                             catch
                                             {
                                                 return null;
                                             }
                                         });
            if (g != generation || current != id || IsDisposed)
                return;
            curve = byLayer;
            var byFile = await Task.Run(() =>
                                        {
                                            try
                                            {
                                                return FromCard(j, count, ip, name, printer);
                                            }
                                            catch
                                            {
                                                return null;
                                            }
                                        });
            if (g != generation || current != id || IsDisposed)
                return;
            if (byFile != null)
            {
                curve = byFile;
                lastAmounts.Clear();
            }
            loaded = id;
        }
        finally
        {
            loading = false;
        }
        if (!IsDisposed)
            ShowLive();
    }
    string PaintSlots(bool active, string estimate)
    {
        Job j;
        bool have = db.jobs.TryGetValue(current, out j) && j.status == "Печатается" && active && estimate != "";
        bool multi = have && j.tools != null && j.tools.Count > 1;
        if (multi)
            LoadCurve(j);
        int activeTool = multi ? j.tools.Where(t => t.Value.slot == activeSlot.ToString())
                                     .Select(t => int.Parse(t.Key))
                                     .DefaultIfEmpty(-1)
                                     .First()
                               : -1;
        decimal sum = 0;
        int mapped = 0;
        foreach (DataGridViewRow row in stock.Rows)
        {
            var r = db.cloud.live.FirstOrDefault(x => x.id == (string)row.Tag);
            if (r == null)
                continue;
            bool slot = r.device == db.printer && r.slot != "";
            bool lit = active && slot && activeSlot >= 0 && r.slot == activeSlot.ToString();
            row.DefaultCellStyle.BackColor = lit ? Color.FromArgb(200, 242, 218) : Color.White;
            row.Cells[6].Value = slot ? (lit ? "▶ " : "") + "A" + (Num(r.slot) + 1) : "—";
            string used = "—", balance = "—", tip = "";
            if (have && slot && j.tools != null)
            {
                var items = j.tools.Where(t => t.Value.slot == r.slot && t.Value.key == r.key).ToList();
                if (items.Count > 0)
                {
                    var plan = items.Sum(t => t.Value.grams);
                    decimal amount = 0;
                    bool available = !multi || curve != null;
                    foreach (var t in items)
                    {
                        if (!available)
                            continue;
                        decimal ratio =
                            !multi ? percent / 100m : curve.Ratio(int.Parse(t.Key), layer, percent, activeTool);
                        decimal v = t.Value.grams * ratio;
                        if (lastAmounts.ContainsKey(t.Key))
                            v = Math.Max(v, lastAmounts[t.Key]);
                        lastAmounts[t.Key] = v;
                        amount += v;
                    }
                    tip = "План " + plan + " г";
                    used = available ? "≈ " + amount.ToString("0.00") + " / " + plan.ToString("0.##")
                                     : "— / " + plan.ToString("0.##");
                    var original = db.cloud.basis.FirstOrDefault(x => x.id == r.id);
                    var prev = db.cloud.Period().LastOrDefault(x => x.id == r.id);
                    if (available && original != null && Fits(r, original, db.printer, r.slot) &&
                        r.weight == (prev == null ? original.weight : prev.after) &&
                        !db.cloud.changes.Any(x => x.task == current))
                        balance = "≈ " + Math.Max(0, r.weight - amount).ToString("0.00");
                    mapped += items.Count;
                    sum += amount;
                }
            }
            row.Cells[4].Value = used;
            row.Cells[4].ToolTipText = Locale.T(tip);
            row.Cells[5].Value = balance;
        }
        if (!multi)
            return estimate;
        string method = curve == null ? (loading ? "Загрузка данных" : "Доступен только план")
                        : curve.file  ? "G-code"
                                      : "Оценка по слоям";
        return "слой " + layer + "/" + layers + "    •    " + method + "    •    " +
               (mapped != j.tools.Count ? "проверьте слоты AMS"
                : curve == null         ? "план " + j.total + " г"
                                        : "расход ≈ " + sum.ToString("0.00") + " из " + j.total + " г");
    }
    Label liveText = new Label();
    ProgressBar progress = new ProgressBar();
    Timer heartbeat = new Timer { Interval = 3000 };
    MQTTnet.Client.IMqttClient feed;
    bool connecting;
    int generation, percent = -1;
    string current = "", phase = "", feedError = "";
    DateTime lastReport = DateTime.MinValue, nextAttempt = DateTime.MinValue, lastSyncRequest = DateTime.MinValue;
    void StopFeed()
    {
        ResetColors();
        host = "";
        generation++;
        current = "";
        phase = "";
        percent = -1;
        lastReport = DateTime.MinValue;
        if (feed != null)
        {
            feed.Dispose();
            feed = null;
        }
    }
    void Report(D msg)
    {
        var id = S(msg, "task_id");
        if (id == "" || id == "0")
            id = S(msg, "subtask_id");
        if (id != "" && id != current)
        {
            ResetColors();
            current = id;
            percent = -1;
            phase = "";
        }
        UpdateStatus(msg);
        if (S(msg, "gcode_state") != "")
            phase = S(msg, "gcode_state");
        int n;
        if (int.TryParse(S(msg, "mc_percent"), out n) && n >= 0 && n <= 100)
            percent = n;
        lastReport = DateTime.UtcNow;
        ShowLive();
    }
    static string LiveEstimate(DB b, string id, int pc)
    {
        Job j;
        if (!b.jobs.TryGetValue(id, out j) || j.status != "Печатается" || j.total <= 0 || pc < 0 || pc > 100)
            return "";
        decimal used = Math.Round(j.total * pc / 100m, 2, MidpointRounding.AwayFromZero);
        string s = "расход ≈ " + used.ToString("0.00") + " из " + j.total.ToString("0.##") + " г";
        if (j.plan == null || j.plan.used.Count != 1)
            return s;
        string k = j.plan.used.Keys.First(), slot;
        if (!j.plan.slots.TryGetValue(k, out slot) || slot == "")
            return s;
        var rows = b.cloud.live.Where(x => x.device == b.printer && x.slot == slot && x.key == k).ToList();
        if (rows.Count != 1 || b.cloud.changes.Any(x => x.task == id))
            return s;
        var reel = rows[0];
        var basis = b.cloud.basis.FirstOrDefault(z => z.id == reel.id);
        var prev = b.cloud.Period().LastOrDefault(e => e.id == reel.id);
        if (basis == null || !Fits(reel, basis, b.printer, slot) ||
            reel.weight != (prev == null ? basis.weight : prev.after))
            return s;
        return "A" + (Num(slot) + 1) + " · " + Shade(k).Split('#') [0].Trim() + "    •    " + s +
               "    •    осталось ≈ " + Math.Max(0, reel.weight - used).ToString("0.00") + " г";
    }
    void ShowLive()
    {
        if (db == null)
            return;
        bool running = db.jobs.Values.Any(x => x.status == "Печатается");
        bool fresh = (DateTime.UtcNow - lastReport).TotalSeconds < 75;
        bool active = phase == "RUNNING" || phase == "PAUSE" || phase == "PREPARE";
        string estimate = fresh && active ? LiveEstimate(db, current, percent) : "";
        estimate = PaintSlots(fresh && active, estimate);
        progress.Value = estimate == "" ? 0 : percent;
        string label = estimate != ""
                           ? (phase == "PAUSE" ? "Пауза" : "Печать") + " " + percent + "%    •    " + estimate
                       : !File.Exists(auth) ? "Для отслеживания печати войдите в Bambu Lab."
                       : fresh && (phase == "FINISH" || phase == "FAILED") && running
                           ? "Печать остановлена или завершена. Ожидаем итог в истории."
                       : !running && !active    ? "Нет активной печати"
                       : feedError != ""        ? feedError
                       : !fresh && percent >= 0 ? "Нет свежих данных принтера. Оценка приостановлена."
                                                : "Ожидаем данные о текущей печати…";
        if (liveText.Text != Locale.T(label))
            liveText.Text = Locale.T(label);
    }
    async void PollFeed()
    {
        ShowLive();
        if (!File.Exists(auth) || db.printer == "" || connecting || busy)
            return;
        var now = DateTime.UtcNow;
        Job j;
        bool known = db.jobs.TryGetValue(current, out j);
        if ((now - lastReport).TotalSeconds < 75 && (now - lastSyncRequest).TotalSeconds > 60 &&
            ((known && j.status == "Печатается" && (phase == "FINISH" || phase == "FAILED")) ||
             (!known && current != "" && phase == "RUNNING")))
        {
            lastSyncRequest = now;
            Sync(false);
            return;
        }
        if (feed != null && feed.IsConnected && (now - lastReport).TotalMinutes < 3 || now < nextAttempt)
            return;
        StopFeed();
        connecting = true;
        feedError = "";
        int g = generation;
        var printer = db.printer;
        try
        {
            var stream = await Task.Run(() => Listen(printer, p =>
                                                              {
                                                                  if (!IsDisposed && IsHandleCreated)
                                                                      BeginInvoke((Action)(() =>
                                                                                           {
                                                                                               if (g == generation)
                                                                                                   Report(p);
                                                                                           }));
                                                              }));
            if (g != generation || IsDisposed)
            {
                stream.Dispose();
                return;
            }
            feed = stream;
            nextAttempt = DateTime.UtcNow.AddMinutes(5);
        }
        catch (Exception)
        {
            if (g == generation)
            {
                feedError = "Нет связи с принтером. Повторное подключение через минуту.";
                nextAttempt = DateTime.UtcNow.AddMinutes(1);
            }
        }
        finally
        {
            connecting = false;
            if (!IsDisposed)
                ShowLive();
        }
    }
    void Draw()
    {
        var c = db.cloud;
        stock.Rows.Clear();
        jobs.Rows.Clear();
        toggle.Text = Locale.T(c.enabled ? "Отключить запись" : "Включить запись");
        toggle.Enabled = File.Exists(auth);
        var confirmed = c.Period().Where(x => x.confirmed).ToList();
        foreach (var r in c.live.OrderBy(z => z.device == db.printer && z.slot != "" ? Num(z.slot) : 100))
        {
            string k = r.key;
            var slot = r.device == db.printer && r.slot != "" ? "A" + (1 + Num(r.slot)) : "—";
            var amount = confirmed.Where(x => x.id == r.id).Sum(x => x.before - x.after);
            var row = stock.Rows[stock.Rows.Add("", Shade(k), r.weight, amount, "—", "—", slot)];
            row.Tag = r.id;
            if (k.Length >= 7 && k.Substring(k.Length - 6).All(Uri.IsHexDigit))
            {
                row.Cells[0].Style.BackColor = ColorTranslator.FromHtml(k.Substring(k.Length - 7));
                row.Cells[0].Style.SelectionBackColor = row.Cells[0].Style.BackColor;
            }
            row.Cells[2].Style.ForeColor = r.weight < 100 ? Color.Firebrick : green;
        }
        var byTask = c.changes.ToLookup(e => e.task);
        int review = 0;
        foreach (var p in db.jobs.OrderByDescending(x => x.Value.time))
        {
            var j = p.Value;
            var entries = byTask[p.Key].ToList();
            string status = JobStatus(j, c, entries);
            if (status == "Проверить" || status == "Частично" || status == "Не списано")
                review++;
            string actual = string.Join(
                ", ", entries.Where(x => x.confirmed).Select(x => Shade(x.key) + " · " + (x.before - x.after) + " г"));
            var row = jobs.Rows[jobs.Rows.Add(j.time, j.name, Locale.T(status), j.total,
                                              actual == "" ? "—" : Locale.T(actual))];
            row.Tag = p.Key;
            row.Cells[1].ToolTipText = j.name + "  № " + p.Key;
            row.Cells[3].ToolTipText =
                string.Join(", ", j.used.Select(x => Shade(x.Key) + " · " + x.Value + Locale.T(" г")));
            row.Cells[4].ToolTipText = Locale.T(actual);
        }
        stock.ClearSelection();
        jobs.ClearSelection();
        DateTime start;
        string period = DateTime.TryParse(c.since, CultureInfo.InvariantCulture,
                                          DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out start)
                            ? " с " + start.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
                            : "";
        summary.Text = Locale.T("Списано" + period + "   " + confirmed.Sum(x => x.before - x.after) +
                                " г     •     Заданий  " + db.jobs.Count + "     •     Проверить  " + review +
                                "     •     " + (db.full ? "История  " + db.last : "История ещё не загружена"));
        login.Visible = !File.Exists(auth);
        ShowLive();
    }
    async void Run(Func<string> action)
    {
        if (busy)
            return;
        busy = true;
        languages.Enabled = login.Enabled = bar.Enabled = false;
        Notice = "Связь с Bambu Cloud…";
        try
        {
            Notice = await Task.Run(action);
            Draw();
        }
        catch (Exception ex)
        {
            if (File.Exists(file))
            {
                db = Json().Deserialize<DB>(File.ReadAllText(file));
                Draw();
            }
            Notice = "Ошибка • " + ex.Message;
            if (!Visible)
                tray.ShowBalloonTip(6000, Locale.T("Учёт филамента"), note.Text, ToolTipIcon.Warning);
        }
        finally
        {
            languages.Enabled = login.Enabled = bar.Enabled = true;
            busy = false;
        }
    }
    void Sync(bool full)
    {
        if (File.Exists(auth))
            Run(() =>
                {
                    db = Fetch(db, full);
                    return db.cloud.message;
                });
        else
            Notice = "Сначала войдите по почте Bambu Lab.";
    }
    void Sign(bool submit)
    {
        string mail = email.Text.Trim(), pin = code.Text.Trim();
        if (!mail.Contains("@") || submit && pin == "")
        {
            Notice = "Укажите почту и, для входа, код из письма.";
            return;
        }
        code.Clear();
        Run(() =>
            {
                if (!submit)
                {
                    Api("user-service/user/sendemail/code", "", new { email = mail, type = "codeLogin" });
                    return "Введите код из письма Bambu Lab в поле «Код».";
                }
                var tok = S(Api("user-service/user/login", "", new { account = mail, code = pin }), "accessToken");
                if (tok == "")
                    throw new Exception("Вход не подтверждён.");
                File.WriteAllBytes(
                    auth, ProtectedData.Protect(Encoding.UTF8.GetBytes(tok), null, DataProtectionScope.CurrentUser));
                BeginInvoke((Action)(() => login.Visible = false));
                db = Fetch(db, true);
                return db.cloud.message;
            });
    }
    readonly ComboBox languages = new ComboBox();
    readonly List<Action> refreshLabels = new List<Action>();
    string rawNote = "";
    string Notice
    {
        set {
            rawNote = value;
            note.Text = Locale.T(value);
        }
    }
    void BindLabels(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control == languages || control == note || control == summary || control == liveText ||
                control == toggle)
                continue;
            if (control is Button || control is Label || control is CheckBox)
            {
                string original = control.Text;
                refreshLabels.Add(() => control.Text = Locale.T(original));
            }
            else if (control is DataGridView)
            {
                foreach (DataGridViewColumn col in ((DataGridView)control).Columns)
                {
                    string original = col.HeaderText;
                    refreshLabels.Add(() => col.HeaderText = Locale.T(original));
                }
            }
            else if (control is Panel)
                BindLabels(control);
        }
    }
    void ApplyLabels()
    {
        SuspendLayout();
        try
        {
            Text = "A1Filament  /  Bambu Lab A1  •  AMS Lite";
            foreach (var update in refreshLabels)
                update();
            tray.Text = "A1Filament • Bambu Lab A1";
            tray.ContextMenu.MenuItems[0].Text = Locale.T("Открыть");
            tray.ContextMenu.MenuItems[1].Text = Locale.T("Завершить");
            note.Text = Locale.T(rawNote);
            Draw();
        }
        finally
        {
            ResumeLayout(true);
        }
    }
    static string FindPython()
    {
        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
        {
            try
            {
                string path = folder.Trim().Trim('"');
                if (path.Length < 3 || path[1] != ':' || path[2] != '\\' ||
                    path.IndexOf("WindowsApps", StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;
                string exe = Path.Combine(path, "python.exe");
                if (File.Exists(exe))
                    return exe;
            }
            catch (ArgumentException)
            {
            }
        }
        return null;
    }
    public Tracker()
    {
        Locale.Apply(Locale.English, false);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Directory.CreateDirectory(dir);
        db = File.Exists(file) ? Json().Deserialize<DB>(File.ReadAllText(file)) : new DB();
        Text = "Филамент   /   Bambu Lab A1     •     AMS Lite";
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(243, 247, 246);
        Padding = new Padding(18);
        ClientSize = new Size(990, 740);
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterScreen;
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9 };
        Controls.Add(panel);
        foreach (int h in new[] { 44, 44, 46, 32, 32, 54, 46, 32, 54 })
            panel.RowStyles.Add(new RowStyle(panel.RowStyles.Count == 1 ? SizeType.AutoSize
                                             : panel.RowStyles.Count == 6 || panel.RowStyles.Count == 8
                                                 ? SizeType.Percent
                                                 : SizeType.Absolute,
                                             h));
        var title = L("Расход филамента    /    Bambu Lab A1");
        title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        title.ForeColor = green;
        title.Margin = new Padding(0);
        var heading = new Panel { Dock = DockStyle.Fill };
        languages.DropDownStyle = ComboBoxStyle.DropDownList;
        languages.Items.AddRange(new object[] { "English", "Русский" });
        languages.SelectedIndex = Locale.English ? 0 : 1;
        languages.Width = 140;
        languages.Dock = DockStyle.Right;
        heading.Controls.Add(languages);
        heading.Controls.Add(title);
        panel.Controls.Add(heading);
        login.AutoSize = true;
        email.Width = 240;
        code.Width = 100;
        code.UseSystemPasswordChar = true;
        login.Controls.AddRange(new Control[] { L("Почта Bambu Lab"), email, B("Получить код", () => Sign(false)),
                                                L("Код"), code, B("Войти и пересчитать", () => Sign(true)) });
        panel.Controls.Add(login);
        bar.Dock = DockStyle.Fill;
        var auto = new CheckBox { Text = "Запуск с Windows", AutoSize = true, Margin = new Padding(12, 9, 4, 0) };
        string startup = @"Software\Microsoft\Windows\CurrentVersion\Run";
        using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(startup)) auto.Checked =
            key != null && key.GetValue("A1Filament") != null;
        auto.CheckedChanged += (o, e) =>
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(startup))
                {
                    if (auto.Checked)
                        key.SetValue("A1Filament", "\"" + Application.ExecutablePath + "\" /tray");
                    else
                        key.DeleteValue("A1Filament", false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };
        toggle = B("Запись Studio", ToggleCloud);
        bar.Controls.AddRange(new Control[] { toggle, B("Обновить", () => Sync(false)),
                                              B("Вся история", () => Sync(true)), B("В трей", () => Hide()),
                                              B("Выйти",
                                                () =>
                                                {
                                                    StopFeed();
                                                    nextAttempt = DateTime.MinValue;
                                                    db.cloud.enabled = false;
                                                    Save(db);
                                                    if (File.Exists(auth))
                                                        File.Delete(auth);
                                                    Draw();
                                                    Notice = "Сеанс завершён. Журнал остался на компьютере.";
                                                }),
                                              auto });
        panel.Controls.Add(bar);
        note.Dock = summary.Dock = DockStyle.Fill;
        Notice = "Войдите для загрузки истории. Код отправляется только Bambu Lab. Остатки загрузятся из библиотеки " +
                 "Bambu Studio.";
        panel.Controls.Add(note);
        summary.ForeColor = green;
        panel.Controls.Add(summary);
        var strip = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(222, 242, 234) };
        liveText.Dock = DockStyle.Fill;
        liveText.ForeColor = green;
        liveText.TextAlign = ContentAlignment.MiddleLeft;
        liveText.Padding = new Padding(9, 0, 0, 0);
        liveText.Font = new Font(Font, FontStyle.Bold);
        progress.Dock = DockStyle.Bottom;
        progress.Height = 6;
        progress.Style = ProgressBarStyle.Continuous;
        strip.Controls.Add(liveText);
        strip.Controls.Add(progress);
        panel.Controls.Add(strip);
        Grid(stock,
             new[] { "", "Материал и цвет", "Studio, г", "Списано, г", "Сейчас / план, г", "Осталось ≈, г", "Слот" },
             new[] { 36, 5, 104, 111, 160, 133, 85 });
        stock.Columns[2].DefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        panel.Controls.Add(stock);
        panel.Controls.Add(L(
            "▶ Активная катушка     •     «Сейчас» и «Осталось» — оценки. Списание в Studio после завершения печати."));
        Grid(jobs, new[] { "Начало", "Модель", "Статус", "План, г", "Списано в Studio" },
             new[] { 152, 205, 152, 88, 5 });
        panel.Controls.Add(jobs);
        tray.Icon = Icon;
        tray.Text = "Филамент • Bambu Lab A1";
        tray.Visible = true;
        tray.DoubleClick += (o, e) =>
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        };
        tray.ContextMenu = new ContextMenu(new[] { new MenuItem("Открыть",
                                                                (o, e) =>
                                                                {
                                                                    Show();
                                                                    Activate();
                                                                }),
                                                   new MenuItem("Завершить", (o, e) =>
                                                                             {
                                                                                 quit = true;
                                                                                 Close();
                                                                             }) });
        FormClosing += (o, e) =>
        {
            if (e.CloseReason == CloseReason.UserClosing && !quit && File.Exists(auth))
            {
                e.Cancel = true;
                Hide();
                tray.ShowBalloonTip(3000, "A1Filament", Locale.T("Учёт продолжается в трее."), ToolTipIcon.Info);
            }
            else
                tray.Dispose();
        };
        for (int i = 0; i < panel.Controls.Count; i++)
            panel.SetCellPosition(panel.Controls[i], new TableLayoutPanelCellPosition(0, i));
        FormClosed += (o, e) =>
        {
            heartbeat.Stop();
            StopFeed();
        };
        heartbeat.Tick += (o, e) => PollFeed();
        heartbeat.Start();
        BindLabels(panel);
        ApplyLabels();
        languages.SelectedIndexChanged += (o, e) =>
        {
            try
            {
                Locale.Apply(languages.SelectedIndex == 0, true);
                ApplyLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };
        timer.Tick += (o, e) => Sync(false);
        timer.Start();
        Shown += (o, e) =>
        {
            if (Environment.GetCommandLineArgs().Contains("/tray") && File.Exists(auth))
                Hide();
            if (File.Exists(auth))
                Sync(true);
        };
    }
    public static void Launch()
    {
        using (var mutex = new System.Threading.Mutex(false, "Local\\A1Filament_1"))
        {
            if (!mutex.WaitOne(0))
            {
                MessageBox.Show(Locale.T("Учёт уже работает. Откройте окно двойным щелчком по значку в трее."));
                return;
            }
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            Application.EnableVisualStyles();
            try
            {
                Application.Run(new Tracker());
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}

class Bootstrap
{
    [STAThread]
    public static void Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (o, e) =>
        {
            if (new System.Reflection.AssemblyName(e.Name).Name != "MQTTnet")
                return null;
            using (var s = typeof(Bootstrap).Assembly.GetManifestResourceStream("MQTTnet.dll")) using (
                var m = new MemoryStream())
            {
                s.CopyTo(m);
                return System.Reflection.Assembly.Load(m.ToArray());
            }
        };
        Tracker.Launch();
    }
}
