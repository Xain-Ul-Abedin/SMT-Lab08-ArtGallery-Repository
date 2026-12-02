using ArtGalleryRazorRepository.Data;
using ArtGalleryRazorRepository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGalleryRazorRepository.Pages.Artworks
{
    public class DeleteModel : PageModel
    {
        private readonly IArtworkRepository _repo;
        private readonly ArtworkImageService _imageService;

        public DeleteModel(IArtworkRepository repo, ArtworkImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        public Artwork Artwork { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            Artwork? found = _repo.GetById(id);
            if (found == null)
                return NotFound();
            Artwork = found;
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Artwork? found = _repo.GetById(id);
            if (found == null)
                return NotFound();

            if (_repo.Delete(id))
                _imageService.DeleteImage(found.ImagePath);

            return RedirectToPage("Index");
        }
    }
}
