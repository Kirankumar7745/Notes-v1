using Microsoft.Extensions.Logging;
using System;
using Notes.Domain.Interface;
using Notes.Domain.ViewModels;

namespace Notes.Infrastructure.Repositories;

/// <summary>
/// Repository for managing notes.
/// Provides methods for retrieving, adding, updating, and deleting notes.
/// </summary>
public class NotesRepository : INotesRepository
{
    private readonly NotesDbContext _context;
    private readonly ILogger<NotesRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotesRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public NotesRepository(NotesDbContext context, ILogger<NotesRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// It will get all notes from the database in reverse chronological order.
    /// </summary>
    /// <returns>List<NotesUIModel></returns>
    public async Task<List<NotesUIModel>?> GetAllNotesAsync()
    {
        try
        {
            _logger.LogInformation("Fetching all notes from the database.");
            var noteEntities = await _context.Notes
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            if (noteEntities == null || noteEntities.Count == 0)
            {
                _logger.LogInformation("No active notes found in the database.");
                return new List<NotesUIModel>();
            }

            var notes = noteEntities
                .Select(n => new NotesUIModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt
                })
                .ToList();

            _logger.LogInformation("Successfully fetched {Count} notes.", notes.Count);
            return notes;
        } catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching notes.");
            throw;
        }
    }

    /// <summary>
    /// Creates a new note in the database.
    /// </summary>
    /// <param name="note"></param>
    /// <returns>created Id</returns>
    public async Task<int> AddNoteAsync(NotesUIModel note)
    {
        try
        {
            _logger.LogInformation("Adding a new note with title: {Title}", note.Title);
            var noteEntity = new NoteModel
            {
                Title = note.Title,
                Content = note.Content
            };
            _context.Notes.Add(noteEntity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Successfully added note with ID: {Id}", noteEntity.Id);
            return noteEntity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding a new note.");
            throw;
        }
    }

    /// <summary>
    /// Updates an existing note in the database.
    /// </summary>
    /// <param name="note"></param>
    /// <returns>true or false</returns>
    public async Task<bool> UpdateNoteAsync(NotesUIModel note)
    {
        try
        {
            _logger.LogInformation("Updating note with ID: {Id}", note.Id);
            var existingNote = await _context.Notes.FindAsync(note.Id);
            if (existingNote == null)
            {
                _logger.LogWarning("Note with ID: {Id} not found.", note.Id);
                return false;
            }

            existingNote.Title = note.Title;
            existingNote.Content = note.Content;
            existingNote.UpdatedAt = note.UpdatedAt;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Successfully updated note with ID: {Id}", note.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating note with ID: {Id}", note.Id);
            return false;
        }
    }

    /// <summary>
    /// Deletes a note from the database (soft delete).
    /// </summary>
    /// <param name="id"></param>
    /// <returns>true or false</returns>
    public async Task<bool> DeleteNoteAsync(int id)
    {
        try
        {
            _logger.LogInformation("Deleting note with ID: {Id}", id);
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                _logger.LogWarning("Note with ID: {Id} not found.", id);
                return false;
            }

            note.IsActive = false; // Soft delete
            await _context.SaveChangesAsync();

            _logger.LogInformation("Successfully deleted note with ID: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting note with ID: {Id}", id);
            throw;
        }
    }
}