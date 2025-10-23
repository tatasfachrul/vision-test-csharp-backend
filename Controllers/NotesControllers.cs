using CSharpSimpleBackend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;

namespace CSharpSimpleBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly ILogger<NotesController> _Logger;

        public NotesController(ILogger<NotesController> logger)
        {
            _Logger = logger;
        }

        // Default Notes
        private static List<CSharpSimpleBackend.Models.Note> Notes = new()
        {
            new CSharpSimpleBackend.Models.Note { Id = 1, Title = "Note 1", Description = "Notes Description 1"}
        };

        // Get All Notes
        [HttpGet]
        public IActionResult GetAll() => Ok(Notes);

        // Get Note by Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var note = Notes.FirstOrDefault(n => n.Id == id);
            return note == null ? NotFound() : Ok(note);
        }

        // Post New Note
        [HttpPost]
        public IActionResult Create(CSharpSimpleBackend.Models.Note note)
        {
            note.Id = Notes.Count > 0 ? Notes.Max(n => n.Id) + 1 : 1;
            Notes.Add(note);
            return Created($"/api/notes/{note.Id}", note);
        }

        // Put Update Note
        [HttpPut("{id}")]
        public IActionResult Update(int id, CSharpSimpleBackend.Models.Note note)
        {
            _Logger.LogInformation($"Updating note with ID: {id}", note);
            var existing = Notes.FirstOrDefault(n => n.Id == id);

            if (existing == null) return NotFound(new { message = $"Document with {id} is not found" });
            existing.Title = note.Title;
            existing.Description = note.Description;
            return Ok(existing);
        }

        // Delete Note
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _Logger.LogInformation($"Deleting note with ID: {id}");
            var note = Notes.FirstOrDefault(n => n.Id == id);
            if (note == null) return NotFound(new { message = $"Document with {id} is not found" });
            Notes.Remove(note);
            return Ok(new { message = "Note deleted successfully" });
        }
    }
}