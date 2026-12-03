using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Notes;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Notes
{
    class CreateNoteViewModel : ObservableObjectBase
    {
        private readonly NoteRepository _noteRepository = new(); // Repository for managing note data.
        public string NoteContent { get; set; } = String.Empty; // The name of the note to be created.
        public required Trainee Trainee { get; set; }
        public ICommand AddNoteCommand { get; } // Command to add a new note.
        public string Title =>
            string.Format(
                Strings.InputPrompt_AddingNoteForTrainee,
                Trainee.Name);

        /// <summary>
        /// Notes can only be created within a <see cref="Trainee"/>
        /// </summary>
        /// <param name="trainee"></param>
        [SetsRequiredMembers]
        public CreateNoteViewModel(Trainee trainee)
        {
            Trainee = trainee;
            AddNoteCommand = new BtnClickAsyncRelayCommand(AddNoteAsync);
        }

        private async Task AddNoteAsync()
        {
            Note n = new() { NoteContent = NoteContent, TraineeId = Trainee.Id };

            try
            {
                await _noteRepository.SaveNoteAsync(n);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving note: {ex}");
            }
        }
    }
}
