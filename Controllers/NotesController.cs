using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using NotesApp.Models;
using NotesApp.Data; // <-- ADD THIS LINE to find InMemoryData

namespace NotesApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetNotes()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (userIdClaim == null)
            {
                // This should not happen for an authorized user, but it's a good safeguard
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim); // Now this is safe
            var userNotes = InMemoryData.Notes.Where(n => n.UserId == userId).ToList();
            return Ok(userNotes);
        }

        [HttpPost]
        public IActionResult CreateNote([FromBody] Note newNote)
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim); // Also safe here
            var note = new Note
            {
                Id = InMemoryData.Notes.Any() ? InMemoryData.Notes.Max(n => n.Id) + 1 : 1,
                Title = newNote.Title,
                Content = newNote.Content,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            InMemoryData.Notes.Add(note);
            return Ok(note);
        }
    }
}