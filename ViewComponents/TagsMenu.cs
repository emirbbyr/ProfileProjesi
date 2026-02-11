using BlogApp.Data.Abstract;
using BlogApp.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BlogApp.ViewComponents
{
    public class TagsMenu:ViewComponent //TagsMenu adında bir Viewomponent tanımladık
    {
        private ITagRepository _tagRepository; //Dependency Injection
        public TagsMenu( ITagRepository tagRepository)
        {
            _tagRepository =tagRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync() //View Component çağrıldığında bu metod çalışır
        {
            return View(await _tagRepository.Tags.ToListAsync());
        }
    }
}