using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace XInfinity;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // Window fade-in
        var windowFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(850))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        BeginAnimation(OpacityProperty, windowFade);

        // Brand panel fades in
        var brandFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(900))
        {
            BeginTime = TimeSpan.FromMilliseconds(180),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        BrandPanel.BeginAnimation(OpacityProperty, brandFade);

        // Logo scales into place
        var logoScale = new DoubleAnimation(0.72, 1, TimeSpan.FromMilliseconds(850))
        {
            BeginTime = TimeSpan.FromMilliseconds(180),
            EasingFunction = new BackEase { Amplitude = 0.18, EasingMode = EasingMode.EaseOut }
        };
        var scale = new System.Windows.Media.ScaleTransform(0.72, 0.72);
        LogoTransform.RenderTransform = scale;
        scale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, logoScale);
        scale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, logoScale);

        // Login card rises and fades in
        var cardFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(750))
        {
            BeginTime = TimeSpan.FromMilliseconds(380),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        LoginCard.BeginAnimation(OpacityProperty, cardFade);

        var rise = new DoubleAnimation(35, 0, TimeSpan.FromMilliseconds(800))
        {
            BeginTime = TimeSpan.FromMilliseconds(380),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        if (LoginCard.RenderTransform is System.Windows.Media.TranslateTransform translate)
            translate.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, rise);
    }

    private void SignIn_Click(object sender, RoutedEventArgs e)
    {
        // UI prototype only: no real authentication is connected yet.
        if (string.IsNullOrWhiteSpace(UsernameBox.Text) ||
            string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            StatusText.Text = "Please enter your username and password.";
            return;
        }

        StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(196, 181, 253));
        StatusText.Text = "Login screen prototype — account services are not connected yet.";
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    private void Close_Click(object sender, RoutedEventArgs e) =>
        Close();
}
