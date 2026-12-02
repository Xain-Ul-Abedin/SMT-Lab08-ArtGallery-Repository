using ArtGalleryRazorRepository.Models;

namespace ArtGalleryRazorRepository.Data
{
    public interface IArtworkRepository
    {
        List<Artwork> GetAll();
        Artwork? GetById(int id);
        void Add(Artwork artwork);
        bool Update(Artwork artwork);
        bool Delete(int id);
    }
}
