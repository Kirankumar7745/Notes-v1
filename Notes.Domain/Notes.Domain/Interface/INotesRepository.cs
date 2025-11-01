using Notes.Domain.ViewModels;

namespace Notes.Domain.Interface;

public interface INotesRepository
{
    Task<List<NotesUIModel>?> GetAllNotesAsync();
    Task<int> AddNoteAsync(NotesUIModel note);
    Task<bool> UpdateNoteAsync(NotesUIModel note);
    Task<bool> DeleteNoteAsync(int id);
}
