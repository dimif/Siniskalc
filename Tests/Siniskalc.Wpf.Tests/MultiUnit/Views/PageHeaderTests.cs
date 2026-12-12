namespace Siniskalc.Wpf.Tests.MultiUnit.Views
{
    using System.ComponentModel;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using Siniskalc.Tests.Common;
    using Siniskalc.Wpf.Views;

    /// <summary>
    /// Tests the header of a page.
    /// </summary>
    [TestFixture]
    [NUnit.Framework.Category(TestKinds.MultiUnit)]
    [Apartment(ApartmentState.STA)]
    internal sealed class PageHeaderTests
    {
        [OneTimeSetUp]
        public void MakeTheApplication()
        {
            if (Application.Current == null)
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Siniskalc.Wpf;component/Styles/SiniskalcStyles.xaml") });
            }
        }

        [Test]
        public void TheHeaderShowsTheNameAndWhatThePageAdds()
        {
            var header = new PageHeader { Title = "Maximus", ColorHex = "#2E6FD0", Content = new TextBlock { Text = "Knight, level 3" }, DataContext = new FakePage() };

            using var hosted = VisualTree.Show(header);

            var texts = VisualTree.Descendants<TextBlock>(header).Select(t => t.Text).ToList();
            Assert.That(texts, Does.Contain("Maximus"));
            Assert.That(texts, Does.Contain("Knight, level 3"));
        }

        [Test]
        public void TheEditedMarkAndResetShowOnlyWhileThePageHasUnsavedEdits()
        {
            var page = new FakePage();
            var header = new PageHeader { Title = "Maximus", DataContext = page };
            using var hosted = VisualTree.Show(header);
            var reset = VisualTree.Descendants<Button>(header).Single(b => Equals(b.Content, "Reset"));
            Assert.That(reset.Visibility, Is.EqualTo(Visibility.Collapsed));

            page.HasPendingChanges = true;

            Assert.That(reset.Visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(reset.Command, Is.SameAs(page.ResetCommand));
        }

        private sealed class FakePage : INotifyPropertyChanged
        {
            private bool hasPendingChanges;

            public event PropertyChangedEventHandler? PropertyChanged;

            public ICommand ResetCommand { get; } = new FakeCommand();

            public bool HasPendingChanges
            {
                get => this.hasPendingChanges;
                set
                {
                    this.hasPendingChanges = value;
                    this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.HasPendingChanges)));
                }
            }
        }

        private sealed class FakeCommand : ICommand
        {
            public event EventHandler? CanExecuteChanged
            {
                add { }
                remove { }
            }

            public bool CanExecute(object? parameter) => true;

            public void Execute(object? parameter)
            {
            }
        }
    }
}
