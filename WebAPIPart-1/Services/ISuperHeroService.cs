using Microsoft.AspNetCore.Mvc;
using WebAPIPart_1.Models;

namespace WebAPIPart_1.Services
{
    public interface ISuperHeroService
    {
        List<SuperHeros> GetAllHeros(); 
        SuperHeros? GetHerosById(int id);
        List<SuperHeros> AddHerosById(SuperHeros obj);
        List<SuperHeros>? UpdateHeros(int id, SuperHeros newobj);
        List<SuperHeros>? DeleteHeros(int id);


    }
}
