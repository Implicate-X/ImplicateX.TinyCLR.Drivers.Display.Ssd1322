using System;
using System.Threading;
using GHIElectronics.TinyCLR.Pins;
using GHIElectronics.TinyCLR.Devices.Gpio;
using GHIElectronics.TinyCLR.Devices.Spi;

namespace ImplicateX.TinyCLR.Drivers.Display
{
	public sealed class Board
	{
		private static class ControllerPin
		{
			public const int ChipSelect = FEZFeather.GpioPin.PC12;
			public const int DataCommand = FEZFeather.GpioPin.PC11;
			public const int Reset = FEZFeather.GpioPin.PC10;
		}

		public SpiDevice SpiDevice { get; private set; } = null!;
		public Ssd1322 Display { get; private set; } = null!;

		private readonly GpioPin chipSelectPin = null!;
		private readonly GpioPin dataCommandPin = null!;
		private readonly GpioPin resetPin = null!;

		public Board()
		{
			var gpioController = GpioController.GetDefault();

			chipSelectPin = gpioController.OpenPin( ControllerPin.ChipSelect );
			dataCommandPin = gpioController.OpenPin( ControllerPin.DataCommand );
			resetPin = gpioController.OpenPin( ControllerPin.Reset );

			chipSelectPin.SetDriveMode( GpioPinDriveMode.Output );
			dataCommandPin.SetDriveMode( GpioPinDriveMode.Output );
			resetPin.SetDriveMode( GpioPinDriveMode.Output );

			chipSelectPin.Write( GpioPinValue.High );
			dataCommandPin.Write( GpioPinValue.Low );
			resetPin.Write( GpioPinValue.High );

			var settings = new SpiConnectionSettings()
			{
				ChipSelectType = SpiChipSelectType.Gpio,
				ChipSelectLine = chipSelectPin,
				ChipSelectActiveState = false,
				ClockFrequency = 1_000_000,
				DataFrameFormat = SpiDataFrame.MsbFirst,
				Mode = SpiMode.Mode0
			};

			var spiController = SpiController.FromName( "GHIElectronics.TinyCLR.NativeApis.STM32H7.SpiController\\5" );

			SpiDevice = spiController.GetDevice( settings );

			Display = new Ssd1322( SpiDevice, chipSelectPin, dataCommandPin, resetPin );

			Display.Clear();
			Display.SetVisible();
			Display.SetBrightness( 0x80 );
			//Display.SetPixel( 127, 31, true );
			//Display.SetPixel( 127, 32, true );
			//Display.SetPixel( 128, 31, true );
			//Display.SetPixel( 128, 32, true );
			Display.Update();
		}

	}
}
