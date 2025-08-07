using DotnetCRUDApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DotnetCRUDApp.Controllers
{
    public class StudentController : Controller
    {

        private String url = "https://localhost:7033/api/StudentAPI/"; //Root URL for getting data from the API
        private HttpClient client = new HttpClient();
        /*public StudentController()
        {

            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }*/

        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result; //Get the data from the API as JSON Format
            if (response.IsSuccessStatusCode)
            {
                String result = response.Content.ReadAsStringAsync().Result; //Read the data as a string of Student objects
                var data = JsonConvert.DeserializeObject<List<Student>>(result); //Deserialize the JSON string to a list of Student objects
                if (data != null)
                {
                    students = data; //Assign the deserialized data to the students list
                }

            }
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Student std)
        {
            String data = JsonConvert.SerializeObject(std); //Serialize the Student object to JSON format
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json"); //Create a StringContent object with the JSON data
            HttpResponseMessage response = client.PostAsync(url, content).Result; //Send a POST request to the API with the JSON data
            if (response.IsSuccessStatusCode)
            {
                TempData["InsertMessage"] = "Student created successfully!"; //Set a success message in TempData
                return RedirectToAction("Index"); //If the request is successful, redirect to the Index action
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; //Get the data from the API as JSON Format
            if(response.IsSuccessStatusCode)
            {
                String result = response.Content.ReadAsStringAsync().Result; //Read the data as a string of Student object
                var data = JsonConvert.DeserializeObject<Student>(result); //Deserialize the JSON string to a Student object
                if (data != null)
                {
                    std = data; //Assign the deserialized data to the std object
                }
            }

            return View(std);
        }

        [HttpPost]
        public IActionResult Edit(Student std)
        {
            String data = JsonConvert.SerializeObject(std); //Serialize the Student object to JSON format
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json"); //Create a StringContent object with the JSON data
            HttpResponseMessage response = client.PutAsync(url + std.studentId, content).Result; //Send a POST request to the API with the JSON data
            if (response.IsSuccessStatusCode)
            {
                TempData["UpdateMessage"] = "Student updated successfully!"; //Set a success message in TempData
                return RedirectToAction("Index"); //If the request is successful, redirect to the Index action
            }
            return View();
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; //Get the data from the API as JSON Format
            if (response.IsSuccessStatusCode)
            {
                String result = response.Content.ReadAsStringAsync().Result; //Read the data as a string of Student object
                var data = JsonConvert.DeserializeObject<Student>(result); //Deserialize the JSON string to a Student object
                if (data != null)
                {
                    std = data; //Assign the deserialized data to the std object
                }
            }

            return View(std);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result; //Get the data from the API as JSON Format
            if (response.IsSuccessStatusCode)
            {
                String result = response.Content.ReadAsStringAsync().Result; //Read the data as a string of Student object
                var data = JsonConvert.DeserializeObject<Student>(result); //Deserialize the JSON string to a Student object
                if (data != null)
                {
                    std = data; //Assign the deserialized data to the std object
                }
            }

            return View(std);
        }

        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteDone(int id)
        {
            HttpResponseMessage response = client.DeleteAsync(url + id).Result; //Get the data from the API as JSON Format
            if (response.IsSuccessStatusCode)
            {
                TempData["DeleteMessage"] = "Student deleted successfully!"; //Set a success message in TempData
                return RedirectToAction("Index"); //If the request is successful, redirect to the Index action
            }

            return View();
        }
    }
}
