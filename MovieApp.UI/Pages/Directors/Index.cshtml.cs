using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Domain.Entities;

namespace MovieApp.UI.Pages.Directors
{
    public class IndexModel : PageModel
    {
        private readonly MovieApp.Data.ApplicationDbContext _context;

        public IndexModel(MovieApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Director> Director { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Director = await _context.Directors.ToListAsync();
        }
    }
}
