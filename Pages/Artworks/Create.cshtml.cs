using ArtGalleryRazorRepository.Data;
using ArtGalleryRazorRepository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGalleryRazorRepository.Pages.Artworks
{
    public class CreateModel : PageModel
    {
        private readonly IArtworkRepository _repo;
        private readonly ArtworkImageService _imageService;

        public CreateModel(IArtworkRepository repo, ArtworkImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        [BindProperty]
        public Artwork Artwork { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                Artwork.ImagePath = await _imageService.SaveImageAsync(Artwork.ImageFile);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Artwork.ImageFile", ex.Message);
                return Page();
            }

            _repo.Add(Artwork);
            return RedirectToPage("Index");
        }
    }
}
