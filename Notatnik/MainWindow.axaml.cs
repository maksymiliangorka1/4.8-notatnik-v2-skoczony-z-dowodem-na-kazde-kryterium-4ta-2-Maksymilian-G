using System;
using Avalonia.Controls;
using Avalonia.Threading;
using Notatnik.ViewModels;

namespace Notatnik;

public partial class MainWindow : Window
{
    private MainViewModel? _subscribedViewModel;

    public MainWindow()
    {
        InitializeComponent();
        Opened += OnWindowOpened;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.RequestTitleFocus -= OnRequestTitleFocus;
        }

        _subscribedViewModel = DataContext as MainViewModel;
        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.RequestTitleFocus += OnRequestTitleFocus;
        }
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        FocusTitleInput();
    }

    private void OnRequestTitleFocus(object? sender, EventArgs e)
    {
        FocusTitleInput();
    }

    private void FocusTitleInput()
    {
        Dispatcher.UIThread.Post(() => TitleTextBox.Focus(), DispatcherPriority.Input);
    }
}
