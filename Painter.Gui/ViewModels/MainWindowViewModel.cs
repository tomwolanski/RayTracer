using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Windows.Input;
using Avalonia;
using Avalonia.Diagnostics.ViewModels;
using Avalonia.Media.Imaging;
using Painter.Akka.Actors;
using Painter.Objects;
using Bitmap = System.Drawing.Bitmap;
using PixelFormat = Avalonia.Platform.PixelFormat;


namespace Painter.Gui.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly PainterActorSystem _gate;

        public string SceneName { get; }

        private IBitmap _image;
        public IBitmap Image
        {
            get => _image;
            set => RaiseAndSetIfChanged(ref _image, value);
        }

        private bool _isWorking;
        public bool IsWorking
        {
            get => _isWorking;
            set 
            {
                if (RaiseAndSetIfChanged(ref _isWorking, value))
                {
                    RenderCommand.RaiseCanExecute();
                    ResetCommand.RaiseCanExecute();
                    ResetToDefaultCommand.RaiseCanExecute();
                    AddSphereCommand.RaiseCanExecute();
                    SetCameraCommand.RaiseCanExecute();
                }
            }
        }

        public Command RenderCommand { get; }
        public Command ResetCommand { get; }
        public Command ResetToDefaultCommand { get; }
        public Command AddSphereCommand { get; }
        public Command SetCameraCommand { get; }

        public bool CanExecute() => !IsWorking;
        
        public MainWindowViewModel(string sceneName)
        {
            SceneName = sceneName;

            _gate = new PainterActorSystem(sceneName);

            RenderCommand = Command.Create(HandleRenderCommand, CanExecute);
            ResetCommand = Command.Create(HandleResetCommand, CanExecute);
            ResetToDefaultCommand = Command.Create(HandleResetToDefaultCommand, CanExecute);
            AddSphereCommand = Command.Create(HandleAddSphereCommand, CanExecute);
            SetCameraCommand = Command.Create(HandleSetCameraCommand, CanExecute);
        }

        private void HandleRenderCommand()
        {
            IsWorking = true;
            
            void UpdateImage(Image img)
            {
                var bmp = (Bitmap) img;
                var bmpData =
                    bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), 
                        ImageLockMode.ReadWrite,
                        bmp.PixelFormat);

                try
                {
                    Image = new Avalonia.Media.Imaging.Bitmap(PixelFormat.Bgra8888,
                    bmpData.Scan0, new PixelSize(bmpData.Width, bmpData.Height), new Vector(25, 25), bmpData.Stride);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            }

            Image = null;
            
            var pic = _gate.Render(
                new Objects.Rect() {X1 = 0, Y1 = 0, X2 = 760, Y2 = 483},
                SelectedReflectionCount);

            pic.Subscribe(UpdateImage, () => IsWorking = false);
        }

        private void HandleResetCommand()
        {
            _gate.Reset();
        }

        private void HandleResetToDefaultCommand()
        {
            _gate.Reset();

            _gate.AddSphere(
                new Vector3D { X = 180, Y = 240, Z = 1700 },
                100,
                new ColorRGB { R = 255, G = 255, B = 0 });

            _gate.AddSphere(
                new Vector3D { X = 710, Y = 20, Z = 2000 },
                200,
                new ColorRGB { R = 255, G = 0, B = 0 });

            _gate.AddSphere(
                new Vector3D { X = 50, Y = 480, Z = 2000 },
                200,
                new ColorRGB { R = 0, G = 255, B = 0 });

            _gate.AddSphere(
                new Vector3D { X = 380, Y = 250, Z = 2000 },
                200,
                new ColorRGB { R = 0, G = 0, B = 255 });

            _gate.SetCamera(
                new Vector3D { X = 0, Y = 0, Z = -10000 },
                new Vector3D { X = 0, Y = 0, Z = 1 });
        }

        private void HandleAddSphereCommand()
        {
            _gate.AddSphere(
                Randomizer.GetRandomVector(500),
                Randomizer.GetRandomDouble(250),
                Randomizer.GetRandomColor());
        }

        private void HandleSetCameraCommand()
        {
            _gate.SetCamera(Randomizer.GetRandomVector(500).Add(-250), new Vector3D());
        }

        public int SelectedReflectionCount { get; set; } = 5;

        public IEnumerable<int> AvaliableReflectionCount { get; } = new int[] { 0, 1, 3, 5, 10 };

    }

    public static class Randomizer
    {
        private readonly static Random _rnd = new Random();

        public static ColorRGB GetRandomColor() => new ColorRGB { R = _rnd.Next(255), G = _rnd.Next(255), B = _rnd.Next(255) };

        public static Vector3D GetRandomVector(double v) => new Vector3D { X = GetRandomDouble(v), Y = GetRandomDouble(v), Z = GetRandomDouble(v) };

        public static double GetRandomDouble(double v) => _rnd.NextDouble() * (v);

    }

}
