using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Microsoft.Toolkit.Uwp.Notifications;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Notifications;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x804 上介绍了“空白页”项模板

namespace KroosClock;

/// <summary>
/// 可用于自身或导航至 Frame 内部的空白页。
/// </summary>
public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
        ((App)App.Current).ClockForKroosRing += InvokeToastAndTip;
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        bool debug = false;
//#if DEBUG
//        debug = true;
//#endif
        if ((e.Parameter is bool sendToast && sendToast) || debug)
        {
            InvokeToastAndTip();
        }
        else
        {
            OperatorImage.Source = new BitmapImage(new Uri("ms-appx:///Assets/kroos.png"));
            TipText.Text = "现在并没有工作。\nzzz......";
        }
    }

    private void InvokeToastAndTip()
    {
        OperatorImage.Source = new BitmapImage(new Uri("ms-appx:///Assets/fang.png"));
        TipText.Text = "起床啦！";
        for (int i = 0; i < 10; i++)
        {
            SendToast();
        }
    }

    private void SendToast()
    {
        ToastContent toastContent = new()
        {
            Visual = new ToastVisual()
            {
                BindingGeneric = new ToastBindingGeneric()
                {
                    Children =
                    {
                        new AdaptiveText()
                        {
                            Text = "起床啦"
                        },
                        new AdaptiveText()
                        {
                            Text = "该去训练了，克洛丝干员！"
                        }
                    }
                }
            },
            Actions = new ToastActionsCustom()
            {
                Buttons =
                {
                    new ToastButton("再睡一会zzz", "snooze")
                    {
                        ActivationType = ToastActivationType.Foreground
                    },
                    new ToastButton("我知道了", "dismiss")
                    {
                        ActivationType = ToastActivationType.Foreground
                    }
                }
            },
            Audio = new ToastAudio()
            {
                Src = new Uri("ms-appx:///Assets/Kroos.wav"),
                Loop = true
            }
        };

        ToastNotification notification = new(toastContent.GetXml());
        ToastNotificationManager.CreateToastNotifier().Show(notification);
    }
}
