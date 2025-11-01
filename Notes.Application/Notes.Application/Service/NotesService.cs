using Notes.Application.Interface;
using Notes.Domain.Interface;
using Notes.Domain.ViewModels;

namespace Notes.Application.Service;

public class NotesService(INotesRepository notesRepository) : INotesService
{
    public async Task<List<NotesUIModel>?> GetAllNotesAsync()
    {
        return await notesRepository.GetAllNotesAsync();
    }

    public async Task<int> AddNoteAsync(NotesUIModel note)
    {
        return await notesRepository.AddNoteAsync(note);
    }

    public async Task<bool> UpdateNoteAsync(NotesUIModel note)
    {
        return await notesRepository.UpdateNoteAsync(note);
    }

    public async Task<bool> DeleteNoteAsync(int id)
    {
        return await notesRepository.DeleteNoteAsync(id);
    }
}
