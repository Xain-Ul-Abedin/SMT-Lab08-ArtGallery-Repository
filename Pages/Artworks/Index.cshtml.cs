using ArtGalleryRazorRepository.Data;
using ArtGalleryRazorRepository.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGalleryRazorRepository.Pages.Artworks
{
    public class IndexModel : PageModel
    {
        private readonly IArtworkRepository _repo;

        public IndexModel(IArtworkRepository repo)
        {
            _repo = repo;
        }

        public List<Artwork> Artworks { get; set; } = new();

        public void OnGet()
        {
            Artworks = _repo.GetAll();
        }
    }
}
