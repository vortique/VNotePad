using PropertyChanged;
using System.Windows;
using System.Windows.Controls;

namespace VNotePad
{
    [AddINotifyPropertyChangedInterface]
    public class MainViewModel
    {
        #region Public Properties

        /// <summary>
        /// Command for when user clicks close button.
        /// </summary>
        public RelayCommand CloseProgramCommand { get; }

        /// <summary>
        /// Command for when user clicks minimize button.
        /// </summary>
        public RelayCommand MinimizeProgramCommand { get; }

        /// <summary>
        /// Command for when user clicks maximize button.
        /// </summary>
        public RelayCommand MaximizeProgramCommand { get; }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MainViewModel()
        {
            string currentDate = DateTime.Now.ToString();

            FileActions = new($"new_file_{currentDate}.txt*", "", "");

            #region Header Bar Actions

            CloseProgramCommand = new RelayCommand(_ => Application.Current.Shutdown());

            MaximizeProgramCommand = new RelayCommand(_ =>
            {
                var window = Application.Current.MainWindow;
                window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
            });

            MinimizeProgramCommand = new RelayCommand(_ => Application.Current.MainWindow.WindowState = WindowState.Minimized);

            #endregion
        }

        #endregion

        #region Sub-ViewModels

        /// <summary>
        /// Sub-ViewModel for file actions. (like opening or saving a file.)
        /// </summary>
        public FileActionsViewModel FileActions { get; set; }

        #endregion

        #region Methods

        #endregion
    }
}
