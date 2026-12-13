using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
namespace ProductCatalog.Pages;
public class AddProductModel:PageModel {
[BindProperty,Required] public string Name {get;set;}="";
[BindProperty,Range(typeof(decimal),"0.01","999999999")] public decimal Price {get;set;}
public bool Submitted {get;private set;}
public void OnPost(){Submitted=ModelState.IsValid;}
}