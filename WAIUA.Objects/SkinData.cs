using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.ComponentModel.__Internals;

namespace WAIUA.Objects;

[INotifyPropertyChanged]
public class SkinData : INotifyPropertyChanged
{
	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	private interface ITaskNotifier<TTask> where TTask : Task
	{
		TTask? Task { get; set; }
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected sealed class TaskNotifier : ITaskNotifier<Task>
	{
		private Task? task;

		Task? ITaskNotifier<Task>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task?(TaskNotifier? notifier)
		{
			return notifier?.task;
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected sealed class TaskNotifier<T> : ITaskNotifier<Task<T>>
	{
		private Task<T>? task;

		Task<T>? ITaskNotifier<Task<T>>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task<T>?(TaskNotifier<T>? notifier)
		{
			return notifier?.task;
		}
	}

	[ObservableProperty]
	private Uri _aresImage;

	[ObservableProperty]
	private string _aresName;

	[ObservableProperty]
	private Uri _buckyImage;

	[ObservableProperty]
	private string _buckyName;

	[ObservableProperty]
	private Uri _bulldogImage;

	[ObservableProperty]
	private string _bulldogName;

	[ObservableProperty]
	private Uri _cardImage;

	[ObservableProperty]
	private string _cardName;

	[ObservableProperty]
	private Uri _classicImage;

	[ObservableProperty]
	private string _classicName;

	[ObservableProperty]
	private Uri _frenzyImage;

	[ObservableProperty]
	private string _frenzyName;

	[ObservableProperty]
	private Uri _ghostImage;

	[ObservableProperty]
	private string _ghostName;

	[ObservableProperty]
	private Uri _guardianImage;

	[ObservableProperty]
	private string _guardianName;

	[ObservableProperty]
	private Uri _judgeImage;

	[ObservableProperty]
	private string _judgeName;

	[ObservableProperty]
	private Uri _largeCardImage;

	[ObservableProperty]
	private Uri _marshalImage;

	[ObservableProperty]
	private string _marshalName;

	[ObservableProperty]
	private Uri _meleeImage;

	[ObservableProperty]
	private string _meleeName;

	[ObservableProperty]
	private Uri _odinImage;

	[ObservableProperty]
	private string _odinName;

	[ObservableProperty]
	private Uri _operatorImage;

	[ObservableProperty]
	private string _operatorName;

	[ObservableProperty]
	private Uri _phantomImage;

	[ObservableProperty]
	private string _phantomName;

	[ObservableProperty]
	private Uri _sheriffImage;

	[ObservableProperty]
	private string _sheriffName;

	[ObservableProperty]
	private Uri _shortyImage;

	[ObservableProperty]
	private string _shortyName;

	[ObservableProperty]
	private Uri _spectreImage;

	[ObservableProperty]
	private string _spectreName;

	[ObservableProperty]
	private Uri _spray1Image;

	[ObservableProperty]
	private string _spray1Name;

	[ObservableProperty]
	private Uri _spray2Image;

	[ObservableProperty]
	private string _spray2Name;

	[ObservableProperty]
	private Uri _spray3Image;

	[ObservableProperty]
	private string _spray3Name;

	[ObservableProperty]
	private Uri _stingerImage;

	[ObservableProperty]
	private string _stingerName;

	[ObservableProperty]
	private Uri _vandalImage;

	[ObservableProperty]
	private string _vandalName;

	private Uri _spray4Image;
	private string _spray4Name;
	private Uri _banditImage;
	private string _banditName;
	private Uri _outlawImage;
	private string _outlawName;
	private Uri _wardenImage;
	private string _wardenName;
	private System.Windows.Visibility _loadoutUnavailableVisibility = System.Windows.Visibility.Collapsed;

	public Uri Spray4Image { get => _spray4Image; set => SetProperty(ref _spray4Image, value); }
	public string Spray4Name { get => _spray4Name; set => SetProperty(ref _spray4Name, value); }
	public Uri BanditImage { get => _banditImage; set => SetProperty(ref _banditImage, value); }
	public string BanditName { get => _banditName; set => SetProperty(ref _banditName, value); }
	public Uri OutlawImage { get => _outlawImage; set => SetProperty(ref _outlawImage, value); }
	public string OutlawName { get => _outlawName; set => SetProperty(ref _outlawName, value); }
	public Uri WardenImage { get => _wardenImage; set => SetProperty(ref _wardenImage, value); }
	public string WardenName { get => _wardenName; set => SetProperty(ref _wardenName, value); }
	public System.Windows.Visibility LoadoutUnavailableVisibility { get => _loadoutUnavailableVisibility; set => SetProperty(ref _loadoutUnavailableVisibility, value); }

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri AresImage
	{
		get
		{
			return _aresImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_aresImage, value))
			{
				_aresImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.AresImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string AresName
	{
		get
		{
			return _aresName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_aresName, value))
			{
				_aresName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.AresNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri BuckyImage
	{
		get
		{
			return _buckyImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_buckyImage, value))
			{
				_buckyImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.BuckyImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string BuckyName
	{
		get
		{
			return _buckyName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_buckyName, value))
			{
				_buckyName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.BuckyNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri BulldogImage
	{
		get
		{
			return _bulldogImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_bulldogImage, value))
			{
				_bulldogImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.BulldogImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string BulldogName
	{
		get
		{
			return _bulldogName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_bulldogName, value))
			{
				_bulldogName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.BulldogNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri CardImage
	{
		get
		{
			return _cardImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_cardImage, value))
			{
				_cardImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.CardImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string CardName
	{
		get
		{
			return _cardName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cardName, value))
			{
				_cardName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.CardNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri ClassicImage
	{
		get
		{
			return _classicImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_classicImage, value))
			{
				_classicImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ClassicImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string ClassicName
	{
		get
		{
			return _classicName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_classicName, value))
			{
				_classicName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ClassicNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri FrenzyImage
	{
		get
		{
			return _frenzyImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_frenzyImage, value))
			{
				_frenzyImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.FrenzyImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string FrenzyName
	{
		get
		{
			return _frenzyName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_frenzyName, value))
			{
				_frenzyName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.FrenzyNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri GhostImage
	{
		get
		{
			return _ghostImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_ghostImage, value))
			{
				_ghostImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GhostImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string GhostName
	{
		get
		{
			return _ghostName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_ghostName, value))
			{
				_ghostName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GhostNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri GuardianImage
	{
		get
		{
			return _guardianImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_guardianImage, value))
			{
				_guardianImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GuardianImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string GuardianName
	{
		get
		{
			return _guardianName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_guardianName, value))
			{
				_guardianName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.GuardianNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri JudgeImage
	{
		get
		{
			return _judgeImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_judgeImage, value))
			{
				_judgeImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.JudgeImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string JudgeName
	{
		get
		{
			return _judgeName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_judgeName, value))
			{
				_judgeName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.JudgeNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri LargeCardImage
	{
		get
		{
			return _largeCardImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_largeCardImage, value))
			{
				_largeCardImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.LargeCardImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri MarshalImage
	{
		get
		{
			return _marshalImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_marshalImage, value))
			{
				_marshalImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MarshalImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string MarshalName
	{
		get
		{
			return _marshalName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_marshalName, value))
			{
				_marshalName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MarshalNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri MeleeImage
	{
		get
		{
			return _meleeImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_meleeImage, value))
			{
				_meleeImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MeleeImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string MeleeName
	{
		get
		{
			return _meleeName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_meleeName, value))
			{
				_meleeName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.MeleeNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri OdinImage
	{
		get
		{
			return _odinImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_odinImage, value))
			{
				_odinImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.OdinImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string OdinName
	{
		get
		{
			return _odinName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_odinName, value))
			{
				_odinName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.OdinNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri OperatorImage
	{
		get
		{
			return _operatorImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_operatorImage, value))
			{
				_operatorImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.OperatorImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string OperatorName
	{
		get
		{
			return _operatorName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_operatorName, value))
			{
				_operatorName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.OperatorNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri PhantomImage
	{
		get
		{
			return _phantomImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_phantomImage, value))
			{
				_phantomImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PhantomImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string PhantomName
	{
		get
		{
			return _phantomName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_phantomName, value))
			{
				_phantomName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.PhantomNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri SheriffImage
	{
		get
		{
			return _sheriffImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_sheriffImage, value))
			{
				_sheriffImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SheriffImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string SheriffName
	{
		get
		{
			return _sheriffName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sheriffName, value))
			{
				_sheriffName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SheriffNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri ShortyImage
	{
		get
		{
			return _shortyImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_shortyImage, value))
			{
				_shortyImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ShortyImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string ShortyName
	{
		get
		{
			return _shortyName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_shortyName, value))
			{
				_shortyName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.ShortyNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri SpectreImage
	{
		get
		{
			return _spectreImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_spectreImage, value))
			{
				_spectreImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SpectreImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string SpectreName
	{
		get
		{
			return _spectreName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_spectreName, value))
			{
				_spectreName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.SpectreNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri Spray1Image
	{
		get
		{
			return _spray1Image;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_spray1Image, value))
			{
				_spray1Image = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray1ImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string Spray1Name
	{
		get
		{
			return _spray1Name;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_spray1Name, value))
			{
				_spray1Name = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray1NamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri Spray2Image
	{
		get
		{
			return _spray2Image;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_spray2Image, value))
			{
				_spray2Image = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray2ImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string Spray2Name
	{
		get
		{
			return _spray2Name;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_spray2Name, value))
			{
				_spray2Name = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray2NamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri Spray3Image
	{
		get
		{
			return _spray3Image;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_spray3Image, value))
			{
				_spray3Image = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray3ImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string Spray3Name
	{
		get
		{
			return _spray3Name;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_spray3Name, value))
			{
				_spray3Name = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.Spray3NamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri StingerImage
	{
		get
		{
			return _stingerImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_stingerImage, value))
			{
				_stingerImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.StingerImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string StingerName
	{
		get
		{
			return _stingerName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_stingerName, value))
			{
				_stingerName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.StingerNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public Uri VandalImage
	{
		get
		{
			return _vandalImage;
		}
		set
		{
			if (!EqualityComparer<Uri>.Default.Equals(_vandalImage, value))
			{
				_vandalImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.VandalImagePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	public string VandalName
	{
		get
		{
			return _vandalName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_vandalName, value))
			{
				_vandalName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedOrChangingArgs.VandalNamePropertyChangedEventArgs);
			}
		}
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[ExcludeFromCodeCoverage]
	public event PropertyChangedEventHandler? PropertyChanged;

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		this.PropertyChanged?.Invoke(this, e);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, IEqualityComparer<T> comparer, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>(T oldValue, T newValue, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<T>(T oldValue, T newValue, IEqualityComparer<T> comparer, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetProperty<TModel, T>(T oldValue, T newValue, IEqualityComparer<T> comparer, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, delegate
		{
		}, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, Action<Task?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, callback, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, delegate
		{
		}, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	protected bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, Action<Task<T>?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, callback, propertyName);
	}

	[GeneratedCode("Microsoft.Toolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "7.1.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion<TTask>(ITaskNotifier<TTask> taskNotifier, TTask? newValue, Action<TTask?> callback, [CallerMemberName] string? propertyName = null) where TTask : Task
	{
		TTask newValue2 = newValue;
		string propertyName2 = propertyName;
		if (taskNotifier.Task == newValue2)
		{
			return false;
		}
		bool num = newValue2?.IsCompleted ?? true;
		taskNotifier.Task = newValue2;
		OnPropertyChanged(propertyName2);
		if (num)
		{
			callback(newValue2);
			return true;
		}
		MonitorTask();
		return true;
		async void MonitorTask()
		{
			try
			{
				await newValue2;
			}
			catch
			{
			}
			if (taskNotifier.Task == newValue2)
			{
				OnPropertyChanged(propertyName2);
			}
			callback(newValue2);
		}
	}
}
