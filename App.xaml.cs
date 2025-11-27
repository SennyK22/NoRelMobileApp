using NoRel.Services;

namespace NoRel
{
    public partial class App : Application
    {
        public static NotesRepository Repo { get; private set; }
        public App(NotesRepository repo)
        {
            InitializeComponent();

            Repo = repo;
            MainPage = new AppShell();
        }
    }
}