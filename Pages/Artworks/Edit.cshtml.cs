using ArtGalleryRazorRepository.Data;
using ArtGalleryRazorRepository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGalleryRazorRepository.Pages.Artworks
{
    public class EditModel : PageModel
    {
        private readonly IArtworkRepository _repo;
        private readonly ArtworkImageService _imageService;

        public EditModel(IArtworkRepository repo, ArtworkImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        [BindProperty]
        public Artwork Artwork { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            Artwork? found = _repo.GetById(id);
            if (found == null)
                return NotFound();
            Artwork = found;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (Artwork.ImageFile != null && Artwork.ImageFile.Length > 0)
            {
                try
                {
                    string? oldPath = Artwork.ImagePath;
                    Artwork.ImagePath = await _imageService.SaveImageAsync(Artwork.ImageFile);
                    _imageService.DeleteImage(oldPath);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Artwork.ImageFile", ex.Message);
                    return Page();
                }
            }

            if (!_repo.Update(Artwork))
                return NotFound();

            return RedirectToPage("Index");
        }
    }
}
