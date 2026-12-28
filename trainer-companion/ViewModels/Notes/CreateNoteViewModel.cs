using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Notes;

namespace trainer_companion.ViewModels.Notes
{
    class CreateNoteViewModel : ObservableObjectBase
    {
        private readonly NoteRepository _noteRepository = new();
        private readonly int _traineeId;
        public string NoteContent { get; set; } = String.Empty;
        public ICommand AddNewNoteCommand { get; }
        public ICommand CancelAddNewNoteCommand { get; }
        public Action? NewNoteAdded;
        public Action? CancelAddNewNote;

        /// <summary>
        /// Notes can only be created within a <see cref="Trainee"/>.
        /// </summary>
        /// <param name="trainee"></param>
        public CreateNoteViewModel(int traineeId)
        {
            _traineeId = traineeId;
            AddNewNoteCommand = new BtnClickAsyncRelayCommand(OnAddNoteClicked);
            CancelAddNewNoteCommand = new BtnClickNoArgsRelayCommand(OnCancelAddNewNoteClicked);
        }

        private async Task OnAddNoteClicked()
        {
            try
            {
                Note n = new() { NoteContent = NoteContent, TraineeId = _traineeId };
                await _noteRepository.SaveAsync(n);
                NewNoteAdded?.Invoke();
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving note:\n{ex}");
            }
        }
        
        private void OnCancelAddNewNoteClicked()
        {
            CancelAddNewNote?.Invoke();
        }
    }
}
