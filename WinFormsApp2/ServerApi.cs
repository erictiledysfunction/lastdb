using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace WinFormsApp2
{
    public class ServerApi
    {
        private readonly HttpClient client = new HttpClient();
        private readonly string baseUrl = "http://localhost/todo_app/";

        public async Task<bool> AddTaskAsync(string taskText, bool pinned)
        {
            var values = new Dictionary<string, string>
            {
                { "task_text", taskText },
                { "pinned", pinned ? "1" : "0" }
            };
            var content = new FormUrlEncodedContent(values);
            try
            {
                var response = await client.PostAsync(baseUrl + "add_task.php", content);
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                return result != null && result.ContainsKey("success") && (bool)result["success"];
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<TaskItem>> GetTasksAsync()
        {
            try
            {
                var response = await client.GetStringAsync(baseUrl + "get_tasks.php");
                return JsonSerializer.Deserialize<List<TaskItem>>(response) ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }
    }

    public class TaskItem
    {
        public int id { get; set; }
        public string task_text { get; set; }
        public bool completed { get; set; }
        public bool pinned { get; set; }
    }
}