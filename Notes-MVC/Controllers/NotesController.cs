// <copyright file="NotesController.cs">
// Copyright (c) 2025 All rights reserved.
// </copyright>
// <file> Notes_MVC\Controllers\NotesController.cs </file>


using Notes.Application.Interface;
using Notes.Domain.ViewModels;
using System.Threading.Tasks;

namespace Notes_MVC.Controllers;

/// <summary>
/// Controller for managing notes.
/// Provides actions for listing, creating, editing, deleting, and displaying sticky notes.
/// </summary>
public class NotesController(ILogger<NotesController> _logger, INotesService notesService) : Controller
{
   

    /// <summary>
    /// Lists all notes in reverse chronological order.
    /// </summary>
    /// <returns>The view displaying the list of notes.</returns>
    public async Task<IActionResult> Index()
    {
        try
        {

            var result = await notesService.GetAllNotesAsync();
           
            _logger.LogInformation("Fetched {Count} notes for Index view.", result);
            return View(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching notes for Index view.");
            return StatusCode(500, "An error occurred while fetching notes.");
        }
    }

    /// <summary>
    /// Creates a new note.
    /// </summary>
    /// <param name="note">The note to create.</param>
    /// <returns>Redirects to the index view if successful; otherwise, returns the index view with validation errors.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(NotesUIModel note)
    {
        try
        {
            if (ModelState.IsValid)
            {
                var result = await notesService.AddNoteAsync(note);   
                _logger.LogInformation("Created new note with title: {Title}", note.Title);
                return RedirectToAction("Index");
            }
            var notes = notesService.GetAllNotesAsync();
            _logger.LogWarning("Note creation failed due to invalid model state.");
            return View("Index", notes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating note.");
            return StatusCode(500, "An error occurred while creating the note.");
        }
    }

    /// <summary>
    /// Edits an existing note.
    /// </summary>
    /// <param name="id">The ID of the note to edit.</param>
    /// <param name="title">The new title.</param>
    /// <param name="content">The new content.</param>
    /// <returns>Redirects to the index view if successful; otherwise, returns not found.</returns>
    [HttpPost]
    public async Task<IActionResult> Edit(int id, string title, string content)
    {
        try
        {
            var result = await notesService.UpdateNoteAsync(new NotesUIModel
            {
                Id = id,
                Title = title,
                Content = content,
                UpdatedAt = DateTime.Now
            });

            if (!result)
            {
                _logger.LogWarning("Edit failed: Note with ID {Id} not found.", id);
                return NotFound();
            }

            _logger.LogInformation("Edited note with ID: {Id}", id);
            return RedirectToAction("Index");
        } catch (Exception ex)
        {
            _logger.LogError(ex, "Error editing note with ID: {Id}", id);
            return StatusCode(500, "An error occurred while editing the note.");
        }
    }

    /// <summary>
    /// Deletes a note.
    /// </summary>
    /// <param name="id">The ID of the note to delete.</param>
    /// <returns>Redirects to the index view if successful; otherwise, returns not found.</returns>
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await notesService.DeleteNoteAsync(id);
            if (!result)
            {
                _logger.LogWarning("Delete failed: Note with ID {Id} not found.", id);
                return NotFound();
            }
            _logger.LogInformation("Deleted note with ID: {Id}", id);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting note with ID: {Id}", id);
            return StatusCode(500, "An error occurred while deleting the note.");
        }
    }

    /// <summary>
    /// Displays sticky notes in reverse chronological order.
    /// </summary>
    /// <returns>The view displaying sticky notes.</returns>
    public async Task<IActionResult> StickyNotes()
    {
        try
        {
            var notes = await notesService.GetAllNotesAsync();
            _logger.LogInformation("Fetched {Count} notes for StickyNotes view.", notes?.Count);
            return View(notes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching notes for StickyNotes view.");
            return StatusCode(500, "An error occurred while fetching sticky notes.");
        }
    }
}
