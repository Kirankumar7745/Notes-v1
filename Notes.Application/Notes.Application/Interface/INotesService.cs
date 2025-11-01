
using Notes.Domain.ViewModels;

namespace Notes.Application.Interface;

public interface INotesService
{
    Task<List<NotesUIModel>?> GetAllNotesAsync();
    Task<int> AddNoteAsync(NotesUIModel note);
    Task<bool> UpdateNoteAsync(NotesUIModel note);
    Task<bool> DeleteNoteAsync(int id);

}
