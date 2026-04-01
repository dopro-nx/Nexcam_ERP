using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System;
using Nexcam_ERP._Windows;

namespace Nexcam_ERP
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        #region UI Setting

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private bool IsMaximized = false;
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (IsMaximized)
                {
                    this.WindowState = WindowState.Normal;
                    this.Width = 1080;
                    this.Height = 720;

                    IsMaximized = false;
                }
                else
                {
                    this.WindowState = WindowState.Maximized;

                    IsMaximized = true;
                }
            }
        }

        private void ExpansionBtn_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                Button button = (Button)sender;
                StackPanel parent = (StackPanel)button.Parent;

                int buttonIndex = parent.Children.IndexOf(button);

                if (buttonIndex + 1 < parent.Children.Count)
                {
                    if (parent.Children[buttonIndex + 1] is StackPanel)
                    {
                        StackPanel stackPanel = (StackPanel)parent.Children[buttonIndex + 1];

                        if (stackPanel != null)
                        {
                            if (stackPanel.Visibility == Visibility.Collapsed)
                            {
                                stackPanel.Visibility = Visibility.Visible;
                                foreach (var child in ((Grid)button.Content).Children)
                                {
                                    if (child is Button extensionbtn)
                                    {
                                        extensionbtn.Content = "︾";
                                        extensionbtn.Margin = new Thickness(0, 9, 0, 0);
                                    }
                                }

                            }
                            else
                            {
                                stackPanel.Visibility -= Visibility.Collapsed;
                                foreach (var child in ((Grid)button.Content).Children)
                                {
                                    if (child is Button extensionbtn)
                                    {
                                        extensionbtn.Content = "》";
                                        extensionbtn.Margin = new Thickness(0);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        return;
                    }
                }
            });
        }

        private void MenuBtn_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (MainGrid.ColumnDefinitions[0].Width != new GridLength(0))
                {
                    MainGrid.ColumnDefinitions.Clear();

                    MainGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(0) });
                    MainGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
                }
                else
                {
                    MainGrid.ColumnDefinitions.Clear();

                    MainGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(250) });
                    MainGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
                }
            });
        }

        private void ExpansionBtn_Click_1(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                Button button = (Button)sender;
                StackPanel parent = (StackPanel)button.Parent;

                int buttonIndex = parent.Children.IndexOf(button);

                if (buttonIndex + 1 < parent.Children.Count)
                {
                    if (parent.Children[buttonIndex + 1] is StackPanel)
                    {
                        StackPanel stackPanel = (StackPanel)parent.Children[buttonIndex + 1];

                        if (stackPanel != null)
                        {
                            if (stackPanel.Visibility == Visibility.Collapsed)
                            {
                                stackPanel.Visibility = Visibility.Visible;
                                foreach (var child in ((Grid)button.Content).Children)
                                {
                                    if (child is Button extensionbtn)
                                    {
                                        extensionbtn.Content = "︾";
                                        extensionbtn.Margin = new Thickness(0, 5, 0, 0);
                                    }
                                }

                            }
                            else
                            {
                                stackPanel.Visibility -= Visibility.Collapsed;
                                foreach (var child in ((Grid)button.Content).Children)
                                {
                                    if (child is Button extensionbtn)
                                    {
                                        extensionbtn.Content = "》";
                                        extensionbtn.Margin = new Thickness(0);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        return;
                    }
                }
            });
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                SearchTxb.Text = string.Empty;
            });
        }

        private void SearchTxb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                //일치하는 항복 View
            }
        }

        #endregion

        #region Log-In
        private void LogIn_Btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Grid button_contents = (Grid)button.Content;
            Label button_content = (Label)button_contents.Children[0];

            Console.WriteLine($"{button.Name} 버튼의 {button_contents.Name} 그리드의 첫번째 요소의 content = \"{button_content.Content}\"");

            if (button_content.Content.ToString() == "로그인")
            {
                LoginWindow loginWindow = new LoginWindow();

                loginWindow.ShowDialog();
            }
            else
            {

            }
        }
        #endregion

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

    }
}
