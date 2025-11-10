using Admin.Models;
using Admin.Services;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Admin.Controllers
{
    [Authorize]
    public class BrandController : Controller
    {
        private readonly BrandServices _brandService;
        private readonly LogServices _logService;
        private readonly string _connectionString;
        public BrandController(IConfiguration configuration)
        {
            _brandService = new BrandServices(configuration);
            _logService = new LogServices(configuration);
            _connectionString = configuration.GetConnectionString("MainConnection");

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Agency()
        {
            var model= _brandService.GetAgencies();
            return View(model);
        }
        // [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddAgency([FromBody] Agency agency)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(agency.Name))
                {
                    return BadRequest(new { message = "Please enter a valid agency name." });
                }

                
            }
            _brandService.AddAgency(agency);
            return Ok(new { message = "Agency added successfully." });

           


        }
        [Authorize(Roles = "Admin,DPD")]
        // [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult UpdateAgency([FromBody] Agency agency)
        {
            if (!ModelState.IsValid)
            {
               
                return BadRequest(ModelState);
            }
            var oldAgency = _brandService.GetAgency(agency.Id);
            if (oldAgency == null)
            {
                return NotFound("Agency not found.");
            }
            var oldagency=_brandService.GetAgency(agency.Id);
            _brandService.UpdateAgency(agency);
            var newAgency = _brandService.GetAgency(agency.Id);

            _logService.AddLog(oldAgency, newAgency, "bdagency", agency.Id);
            return Ok(new { message = "Agency updated successfully" });
        }

        [HttpGet]
        public IActionResult Brand()
        {
            var model= _brandService.GetBrand();

            return View(model);
        }
        [HttpPost]
        public IActionResult GetPagedBrands()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var search = Request.Form["search[value]"].FirstOrDefault();
            string subcategoryIdStr = Request.Form["subcategoryId"];
            string statusFilter = Request.Form["status"];

            int pageSize = string.IsNullOrWhiteSpace(length) ? 0 : Convert.ToInt32(length);
            int skip = string.IsNullOrWhiteSpace(start) ? 0 : Convert.ToInt32(start);

            var (recordsTotal, data) = _brandService.GetPagedBrands(skip, pageSize, search, subcategoryIdStr, statusFilter);

            return Json(new
            {
                draw,
                recordsFiltered = recordsTotal,
                recordsTotal,
                data
            });
        }

        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddBrand([FromBody]AddBrandViewModel addBrandViewModel)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(addBrandViewModel.brandName))
                {
                    return BadRequest(new { message = "Please enter a valid brand name." });
                }


            }
            _brandService.AddBrand(addBrandViewModel);
            return Ok(new { message = "Brand added successfully." });

          

          
        }
        [Authorize(Roles = "Admin,DPD")]
        // [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult UpdateBrand([FromBody]AddBrandViewModel addBrandViewModel)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldBrand = _brandService.GetBrandById(addBrandViewModel.brandId);
            if (oldBrand == null)
            {
                return NotFound("Brand not found.");
            }

            _brandService.UpdateBrand(addBrandViewModel);
            var newBrand = _brandService.GetBrandById(addBrandViewModel.brandId);

            _logService.AddLog(oldBrand, newBrand, "bdbrand", addBrandViewModel.brandId);
         
            return Ok(new { message = "Brand updated successfully" });
        }

        [HttpGet]
        public JsonResult GetBrandsBySubcategory(int subcategoryId)
        {
            var brands= _brandService.GetBrandsBySubcategory(subcategoryId);
           
                return Json(brands);
            
        }

        public IActionResult Caption()

        { var model= _brandService.GetCaption(11821,5);
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddCaption([FromBody]AddCaptionViewModel addCaptionViewModel)
        {

            if (!ModelState.IsValid)
            {
                if (addCaptionViewModel.captionName == null)
                {
                    TempData["ErrorMessage"] = "Please fill caption  name.";
                }
                return RedirectToAction("Caption");
            }
            _brandService.AddCaption(addCaptionViewModel);

            return RedirectToAction("Caption");
           
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult UpdateCaption([FromBody] AddCaptionViewModel addCaptionViewModel)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldCaption = _brandService.GetCaptionById(addCaptionViewModel.Id);
            if (oldCaption == null)
            {
                return NotFound("Caption not found.");
            }

            _brandService.UpdateCaption(addCaptionViewModel);

            var newCaption = _brandService.GetCaptionById(addCaptionViewModel.Id);

            _logService.AddLog(oldCaption, newCaption, "bdcaption", addCaptionViewModel.Id);

          
            return Ok(new { message = "Caption updated successfully" });
        }
        [HttpPost]
        public IActionResult GetCaptions()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var search = Request.Form["search[value]"].FirstOrDefault();
            string brandIdStr = Request.Form["brandId"];
          
            string commercialIdStr = Request.Form["commercialId"];
            //string statusFilter = Request.Form["status"];
            string statusFilter = Request.Form["status"];
            string normalizedStatus = null;

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "all")
            {
                if (statusFilter == "active")
                    normalizedStatus = "1";
                else if (statusFilter == "inactive")
                    normalizedStatus = "0";
            }

            var lastSeenInsertDateStr = Request.Form["lastSeenInsertDate"].FirstOrDefault();

            DateTime? lastSeenInsertDate = null;
            if (!string.IsNullOrWhiteSpace(lastSeenInsertDateStr) && DateTime.TryParse(lastSeenInsertDateStr, out var parsedDate))
            {
                lastSeenInsertDate = parsedDate;
            }
         


            int pageSize = string.IsNullOrWhiteSpace(length) ? 0 : Convert.ToInt32(length);
           int skip = string.IsNullOrWhiteSpace(start) ? 0 : Convert.ToInt32(start);

            var (recordsTotal, data) = _brandService.GetPagedCaption(pageSize, search, skip, brandIdStr, commercialIdStr, statusFilter);

            return Json(new
            {
                draw,
                recordsFiltered = recordsTotal,
                recordsTotal,
                data
            });
           
        }

        public IActionResult Category()
        {
            var model= _brandService.GetCategory();
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddCategory([FromBody] Category category)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(category.Name))
                {
                    return BadRequest(new { message = "Please enter a valid category name." });
                }


            }
            _brandService.AddCategory(category);
            return Ok(new { message = "Category added successfully." });

           
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditCategory([FromBody] Category category)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }

            var oldCategory = _brandService.GetCategoryById(category.Id);
            if (oldCategory == null)
            {
                return NotFound("Category not found.");
            }

            _brandService.UpdateCategory(category);
            var newCategory = _brandService.GetCategoryById(category.Id);

            _logService.AddLog(oldCategory, newCategory, "bdcategory", category.Id);

           
            return Ok(new { message = "Category updated successfully" });
        }
        public IActionResult CommercialType()
        {
            var model=_brandService.GetCommercialType();
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddCommercialType([FromBody] CommercialType commercialType)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(commercialType.Name))
                {
                    return BadRequest(new { message = "Please enter a valid commercial type name." });
                }


            }
            _brandService.AddCommercialType(commercialType);
            return Ok(new { message = "Commercial Type added successfully." });
           
        }

        [HttpPost]
        public JsonResult GetPagedCompanies()
        {
            try
            {
                int draw = Convert.ToInt32(Request.Form["draw"]);
                int start = Convert.ToInt32(Request.Form["start"]);
                int length = Convert.ToInt32(Request.Form["length"]);
                string search = Request.Form["search[value]"];
                string agencyId = Request.Form["agencyId"];
                string status = Request.Form["status"];

            
                var (totalRecords, filteredRecords, companies) = _brandService.GetPagedCompanies(draw, start, length, search, agencyId, status);

                return Json(new
                {
                    draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = filteredRecords,
                    data = companies
                });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditCommercialType([FromBody] CommercialType commercialType)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldCommercialtype = _brandService.GetCommercialTypeById(commercialType.Id);
            if (oldCommercialtype == null)
            {
                return NotFound("CommerciAl Type not found.");
            }

            _brandService.UpdateCommercialType(commercialType);
            var newCommercialType = _brandService.GetCommercialTypeById(commercialType.Id);

            _logService.AddLog(oldCommercialtype, newCommercialType, "bdcommercialtype", commercialType.Id);
            
            return Ok(new { message = "Commercial type updated successfully" });
        }

        public IActionResult Company()
        {
            var model=_brandService.GetCompany();
            return View(model);
        }
        [HttpGet]
        public JsonResult GetCompaniesByAgency(int agencyId)
        {
            var companies = _brandService.GetCompany(agencyId); // Filter logic
            return Json(companies);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddCompany([FromBody]AddCompanyViewModel addCompanyViewModel)
        {
            if (string.IsNullOrWhiteSpace(addCompanyViewModel.Name))
            {
                return BadRequest(new { errors = new { Name = new[] { "Please fill company name." } } });
            }

            _brandService.AddCompany(addCompanyViewModel);

            return Ok(new { success = true, message = "Company added successfully." });
            
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditCompany([FromBody] AddCompanyViewModel addCompanyViewModel)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldCompany = _brandService.GetCompanyById(addCompanyViewModel.Id);
            if (oldCompany == null)
            {
                return NotFound("Company not found.");
            }
            _brandService.UpdateCompany(addCompanyViewModel);
           
            var newCompany = _brandService.GetCompanyById(addCompanyViewModel.Id);

            _logService.AddLog(oldCompany, newCompany, "bdcompany", addCompanyViewModel.Id);

          
            return Ok(new { message = "Company updated successfully" });
        }
        

        public IActionResult SubCategory()
        {
            var model = _brandService.GetSubcategory();
            ViewBag.SelectedCategoryId =  0;
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddSubcategory([FromBody] AddSubcategoryViewModel addSubcategoryViewModel)
        {

            //if (!ModelState.IsValid)
            //{
                if (addSubcategoryViewModel.Name == null)
                {
                    TempData["SubcategoryMessage"] = "Please fill subcategory name.";
                return RedirectToAction("Subcategory");
            }
                
               
            //}
            _brandService.AddSubcategory(addSubcategoryViewModel);

            return RedirectToAction("Subcategory");

        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditSubcategory([FromBody] AddSubcategoryViewModel addSubcategoryViewModel)
        {

            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldSubcategory = _brandService.GetSubcategoryById(addSubcategoryViewModel.Id);
            if (oldSubcategory == null)
            {
                return NotFound("Subcategory not found.");
            }

            _brandService.UpdateSubcategory(addSubcategoryViewModel);

            var newSubcategory = _brandService.GetSubcategoryById(addSubcategoryViewModel.Id);

            _logService.AddLog(oldSubcategory, newSubcategory, "bdsubcategory", addSubcategoryViewModel.Id);

            return Ok(new { message = "Subcategory updated successfully" });
           
        }
        [HttpGet]
        public JsonResult GetSubcategoriesByCategoryId(int categoryId)
        {
            SubcategoryViewModel model = _brandService.GetSubcategory(categoryId);
           
            ViewBag.SelectedCategoryId = categoryId;
            return Json(model.Subcategories);
        }

        public IActionResult Variant()
        {
            var model = _brandService.GetVarient();
            return View(model);
        }
    }
}
