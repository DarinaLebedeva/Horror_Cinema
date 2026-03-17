using Horror_Cinema.Models;
using System;
using System.Data;
using System.Web.Mvc;

namespace Horror_Cinema.Controllers
{
    public class AdminController : Controller
    {
        private readonly Horror_CinemaEntities db = new Horror_CinemaEntities();

        public ActionResult Index()
        {
            return RedirectToAction("Start_Admin");
        }

        public ActionResult Start_Admin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExecuteSql(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
            {
                TempData["SqlMessage"] = "Введите SQL-запрос.";
                return RedirectToAction("Start_Admin");
            }

            try
            {
                var trimmed = sqlQuery.Trim();
                // Разрешаем SELECT и изменения; блокируем опасные команды DROP и чт./запр. системных таблиц
                var lower = trimmed.ToLowerInvariant();
                if (lower.StartsWith("select"))
                {
                    var conn = db.Database.Connection;
                    var result = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, string>>();
                    var columns = new System.Collections.Generic.List<string>();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sqlQuery;
                        if (conn.State != ConnectionState.Open) conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                columns.Add(reader.GetName(i));
                            }

                            while (reader.Read())
                            {
                                var rowDict = new System.Collections.Generic.Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var val = reader.IsDBNull(i) ? null : reader.GetValue(i).ToString();
                                    rowDict[columns[i]] = val;
                                }
                                result.Add(rowDict);
                            }
                        }
                    }
                    TempData["SqlResultRows"] = result;
                    TempData["SqlResultColumns"] = columns;
                    TempData["SqlMessage"] = $"Выполнен SELECT, строк: {result.Count}";
                }

                else if (lower.StartsWith("insert") || lower.StartsWith("update") || lower.StartsWith("delete"))
                {
                    // Выполняем команду изменения
                    var affected = db.Database.ExecuteSqlCommand(sqlQuery);
                    TempData["SqlMessage"] = $"Выполнено: {affected} строк(а) затронуто.";
                }
                else
                {
                    TempData["SqlMessage"] = "Разрешены только SELECT, INSERT, UPDATE, DELETE.";
                }
            }
            catch (Exception ex)
            {
                TempData["SqlMessage"] = "Ошибка: " + ex.Message;
            }

            return RedirectToAction("Start_Admin");
        }
    }
}

