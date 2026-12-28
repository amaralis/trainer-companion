using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Notes;

namespace trainer_companion.ViewModels.Notes
{
    internal class TraineeNotesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private readonly NoteRepository _noteRepository = new();
        private readonly int _traineeId;
        public ObservableCollection<Note> Notes { get; } = new();

        public TraineeNotesViewModel(int traineeId)
        {
            _traineeId = traineeId;
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                List<Note> notes = await _noteRepository.GetByTraineeIdAsync(_traineeId);
                Notes.Clear();

                foreach (Note n in notes)
                {
                    Notes.Add(n);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error fetching notes for trainee with id {_traineeId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
        
        public async Task UpdateAsync()
        {
            
            try
            {
                IsLoading = true;
                List<Note> notes = await _noteRepository.GetByTraineeIdAsync(_traineeId);
                Notes.Clear();

                foreach (Note n in notes)
                {
                    Notes.Add(n);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error fetching notes for trainee with id {_traineeId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }         
        }
    }
}
