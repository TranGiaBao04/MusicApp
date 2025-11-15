using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.Models
{
    /// <summary>
    /// Model cho App Settings - bind vào UI.
    /// </summary>
    public class AppSettings : INotifyPropertyChanged
    {
        private string _theme;
        private string _language;
        private int _fontSize;
        private float _defaultVolume;
        private bool _autoPlay;
        private int _crossfadeDuration;
        private int _visualizerStyle;
        private string _visualizerColor;

        // ✅ Default = 50 để sóng nhạc không bị tắt khi khởi động
        private int _visualizerSensitivity = 50;

        private string _defaultMusicFolder;
        private bool _autoScanOnStartup;

        public int Id { get; set; } = 1;

        // Appearance
        public string Theme
        {
            get => _theme;
            set
            {
                if (_theme != value)
                {
                    _theme = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Language
        {
            get => _language;
            set
            {
                if (_language != value)
                {
                    _language = value;
                    OnPropertyChanged();
                }
            }
        }

        public int FontSize
        {
            get => _fontSize;
            set
            {
                if (_fontSize != value)
                {
                    _fontSize = value;
                    OnPropertyChanged();
                }
            }
        }

        // Playback
        public float DefaultVolume
        {
            get => _defaultVolume;
            set
            {
                if (Math.Abs(_defaultVolume - value) > 0.001f)
                {
                    _defaultVolume = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool AutoPlay
        {
            get => _autoPlay;
            set
            {
                if (_autoPlay != value)
                {
                    _autoPlay = value;
                    OnPropertyChanged();
                }
            }
        }

        public int CrossfadeDuration
        {
            get => _crossfadeDuration;
            set
            {
                if (_crossfadeDuration != value)
                {
                    _crossfadeDuration = value;
                    OnPropertyChanged();
                }
            }
        }

        // Visualizer
        public int VisualizerStyle
        {
            get => _visualizerStyle;
            set
            {
                if (_visualizerStyle != value)
                {
                    _visualizerStyle = value;
                    OnPropertyChanged();
                }
            }
        }

        public string VisualizerColor
        {
            get => _visualizerColor;
            set
            {
                if (_visualizerColor != value)
                {
                    _visualizerColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public int VisualizerSensitivity
        {
            get => _visualizerSensitivity;
            set
            {
                if (_visualizerSensitivity != value)
                {
                    _visualizerSensitivity = value;
                    OnPropertyChanged();
                }
            }
        }

        // Library
        public string DefaultMusicFolder
        {
            get => _defaultMusicFolder;
            set
            {
                if (_defaultMusicFolder != value)
                {
                    _defaultMusicFolder = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool AutoScanOnStartup
        {
            get => _autoScanOnStartup;
            set
            {
                if (_autoScanOnStartup != value)
                {
                    _autoScanOnStartup = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime LastUpdated { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
