using System;
using System.Collections.Generic;
using System.Linq;
using libr1.Models;

namespace libr1.Services
{
    public class LibraryMemento
    {
        public List<Book> Books { get; set; }
        public List<Reader> Readers { get; set; }
        public List<Loan> Loans { get; set; }
        public DateTime Timestamp { get; set; }

        public LibraryMemento(List<Book> books, List<Reader> readers, List<Loan> loans)
        {
            Books = books.Select(b => (Book)b.Clone()).ToList();
            Readers = readers.Select(r => (Reader)r.Clone()).ToList();
            Loans = loans.Select(l => (Loan)l.Clone()).ToList();
            Timestamp = DateTime.Now;
        }
    }

    public class UndoManager
    {
        private readonly Stack<LibraryMemento> _undoStack = new Stack<LibraryMemento>();
        private readonly Stack<LibraryMemento> _redoStack = new Stack<LibraryMemento>();
        private readonly int _maxHistory = 50;

        public void SaveState(List<Book> books, List<Reader> readers, List<Loan> loans)
        {
            _undoStack.Push(new LibraryMemento(books, readers, loans));
            _redoStack.Clear();

            if (_undoStack.Count > _maxHistory)
            {
                var list = _undoStack.ToList();
                list.RemoveAt(0);
                _undoStack.Clear();
                foreach (var item in list)
                    _undoStack.Push(item);
            }
        }

        public LibraryMemento Undo(List<Book> currentBooks, List<Reader> currentReaders, List<Loan> currentLoans)
        {
            if (_undoStack.Count <= 1) return null;

            var current = new LibraryMemento(currentBooks, currentReaders, currentLoans);
            _redoStack.Push(current);

            var previous = _undoStack.Pop();
            return _undoStack.Peek();
        }

        public LibraryMemento Redo()
        {
            if (!_redoStack.Any()) return null;
            var state = _redoStack.Pop();
            _undoStack.Push(state);
            return state;
        }

        public bool CanUndo => _undoStack.Count > 1;
        public bool CanRedo => _redoStack.Any();
        public int UndoCount => _undoStack.Count - 1;
    }
}