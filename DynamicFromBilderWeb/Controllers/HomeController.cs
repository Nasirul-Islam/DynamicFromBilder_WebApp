using System.Diagnostics;
using DynamicFromBilderWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DynamicFromBilderWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult FormsDt()
        {
            return View();
        }

        public async Task<IActionResult> Forms()
        {
            List<FormModel> forms = new List<FormModel>();

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5064/");
                    var response = await client.GetAsync("api/AllForms");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        forms = JsonConvert.DeserializeObject<List<FormModel>>(json);
                    }
                    else
                    {
                        ViewBag.Error = "Failed to load forms from API.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred: " + ex.Message;
            }

            return View(forms);
        }

        [HttpPost]
        public async Task<IActionResult> GetFormsData()
        {
            int draw = Convert.ToInt32(Request.Form["draw"].FirstOrDefault());
            int start = Convert.ToInt32(Request.Form["start"].FirstOrDefault());  
            int length = Convert.ToInt32(Request.Form["length"].FirstOrDefault());  

            List<FormModel> forms = new List<FormModel>();
            int recordsTotal = 0;

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5064/");
                    var response = await client.GetAsync("api/AllForms");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        forms = JsonConvert.DeserializeObject<List<FormModel>>(json);
                        recordsTotal = forms.Count;

                        // Pagination: start theke length porjonto slice
                        forms = forms.Skip(start).Take(length).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred: " + ex.Message;
            }

            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsTotal,
                data = forms.Select(f => new
                {
                    f.FormId,
                    f.Title
                })
            });
        }



        public async Task<IActionResult> Preview(int id)
        {
            List<FieldModel> fields = new List<FieldModel>();
            FormModel form = null;

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5064/");
                    var response = await client.GetAsync($"api/Form/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        form = JsonConvert.DeserializeObject<FormModel>(json);

                        if (form != null && !string.IsNullOrEmpty(form.FieldsJson))
                        {
                            fields = JsonConvert.DeserializeObject<List<FieldModel>>(form.FieldsJson);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Failed to load form from API.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred: " + ex.Message;
            }

            ViewBag.FormTitle = form?.Title ?? "Form Preview";
            ViewBag.FormId = form?.FormId;
            return View(fields);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
