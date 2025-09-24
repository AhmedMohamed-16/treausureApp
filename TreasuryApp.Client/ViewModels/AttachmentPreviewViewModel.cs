using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TreasuryApp.Client.ViewModels
{
    public partial class AttachmentPreviewViewModel : ObservableObject
    {
        [ObservableProperty] private Bitmap imageSource;
        [ObservableProperty] private string fileName;
        [RelayCommand] private void Download()
        {
            // TODO: Implement download logic
        }
    }
}
