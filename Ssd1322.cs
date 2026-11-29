using System;
using System.Threading;
using GHIElectronics.TinyCLR.Devices.Gpio;
using GHIElectronics.TinyCLR.Devices.Spi;

namespace ImplicateX.TinyCLR.Drivers.Display
{
	/// <summary>Provides synchronous write-only command and data transfers to an SSD1322.</summary>
	public interface ISsd1322Transport
	{
		/// <summary>Writes one command byte.</summary>
		void WriteCommand( byte command );

		/// <summary>Writes all data before returning; the caller may reuse the buffer afterwards.</summary>
		void WriteData( byte[] data );
	}

	/// <summary>
	/// Provides control of a 256 × 64 monochrome SSD1322 display over four-wire SPI or a supplied transport.
	/// </summary>
	/// <remarks>Maintains a one-bit framebuffer that can be cleared, populated from a bitmap, or updated pixel by
	/// pixel. Call <see cref="Update"/> to send the framebuffer to the display. The driver owns and releases the opened
	/// GPIO pins; the caller retains ownership of the SPI device or supplied transport.</remarks>
	public sealed partial class Ssd1322 : IDisposable
	{
		public const int Width = 256;
		public const int Height = 64;
		private const int FrameBufferSize = Width * Height / 8;
		private const int BytesPerPixelRow = Width / 8;
		private const int DisplayBytesPerRow = Width / 2;
		private const int RamColumnCount = 120;
		private const byte OnPixel = 0x0F;
		private readonly SpiDevice spiDevice = null!;
		private readonly ISsd1322Transport transport = null!;
		private readonly GpioPin chipSelectPin = null!;
		private readonly GpioPin dataCommandPin = null!;
		private readonly GpioPin resetPin = null!;
		private readonly int columnOffset = 28;
		private readonly byte[] frameBuffer = new byte[ FrameBufferSize ];
		private readonly byte[] rowBuffer = new byte[ DisplayBytesPerRow ];
		private bool disposed;

		/// <summary>
		/// Creates and initializes a 256x64 monochrome SSD1322 display using four-wire SPI.
		/// </summary>
		/// <param name="spiDevice">Configured four-wire SPI device.</param>
		/// <param name="gpioController">Controller used to open the D/C and optional reset pins.</param>
		/// <param name="dataCommandPinNumber">GPIO pin connected to D/C#.</param>
		/// <param name="resetPinNumber">GPIO pin connected to RES#, or -1 if reset is not wired.</param>
		/// <param name="columnOffset">First GDDRAM column used by the panel; commonly 28 for 256x64 modules.</param>
		public Ssd1322( SpiDevice spiDevice, GpioPin chipSelectPin, GpioPin dataCommandPin, GpioPin resetPin, int columnOffset = 28 )
		{
			_ = (spiDevice!, chipSelectPin, dataCommandPin, resetPin, columnOffset) switch
			{
				(null, _, _, _, _ ) => throw new ArgumentNullException( nameof( spiDevice ) ),
				(_, null, _, _, _ ) => throw new ArgumentNullException( nameof( chipSelectPin ) ),
				(_, _, null, _, _ ) => throw new ArgumentNullException( nameof( dataCommandPin ) ),
				(_, _, _, null, _ ) => throw new ArgumentNullException( nameof( resetPin ) ),
				(_, _, _, _, < 0 )	=> throw new ArgumentOutOfRangeException( nameof( columnOffset ) ),
				_ => 0
			};

			this.spiDevice = spiDevice;
			this.chipSelectPin = chipSelectPin;
			this.dataCommandPin = dataCommandPin;
			this.resetPin = resetPin;
			this.columnOffset = columnOffset;

			dataCommandPin.Write( GpioPinValue.Low );
			dataCommandPin.Write( GpioPinValue.High );
			dataCommandPin.Write( GpioPinValue.Low );

			HardReset();
			Initialize();
		}

		/// <summary>Creates a display using a caller-owned write-only transport.</summary>
		/// <param name="transport">Transport configured for the panel's interface.</param>
		/// <param name="gpioController">Controller used to open the optional reset pin.</param>
		/// <param name="resetPinNumber">Pin connected to RES#, or -1 if reset is not wired.</param>
		/// <param name="columnOffset">First GDDRAM column used by the panel.</param>
		public Ssd1322( ISsd1322Transport transport, GpioPin chipSelectPin, GpioPin dataCommandPin, GpioPin resetPin, int columnOffset = 28 )
		{
			if( dataCommandPin == null ) throw new ArgumentNullException( nameof( dataCommandPin ) );
			if( resetPin == null ) throw new ArgumentNullException( nameof( resetPin ) );
			if( columnOffset < 0 || columnOffset > RamColumnCount - ( Width / 4 ) )
				throw new ArgumentOutOfRangeException( nameof( columnOffset ) );

			this.transport = transport ?? throw new ArgumentNullException( nameof( transport ) );
			this.columnOffset = columnOffset;
			this.chipSelectPin = chipSelectPin ?? throw new ArgumentNullException( nameof( chipSelectPin ) );

			HardReset();
			Initialize();
		}

		/// <summary>
		/// Pulses the reset pin high, low, then high, with 10 ms delays between transitions.
		/// </summary>
		/// <remarks>No reset is performed if no reset pin is configured.</remarks>
		private void HardReset()
		{
			if( resetPin == null )
			{
				return;
			}

			resetPin.Write( GpioPinValue.High );
			Thread.Sleep( 10 );
			resetPin.Write( GpioPinValue.Low );
			Thread.Sleep( 10 );
			resetPin.Write( GpioPinValue.High );
			Thread.Sleep( 10 );
		}

		/// <summary>
		/// Initializes the display controller and turns on the display.
		/// </summary>
		/// <remarks>Configures display timing, voltage, contrast, and grayscale settings, then clears and updates the
		/// display before enabling normal display mode.</remarks>
		private void Initialize()
		{
			Send( Command.SetCommandLock, 0x12 );
			Send( Command.SetDisplayOff );
			Send( Command.SetRemapAndDualCOMLineMode, 0x14, 0x01 );
			Send( Command.SetDisplayStartLine, 0x00 );
			Send( Command.SetDisplayOffset, 0x00 );
			Send( Command.SetMultiplexRatio, ( byte )( Height - 1 ) );
			Send( Command.SetFunctionSelection, 0x01 );
			Send( Command.SetPhaseLength, 0xE2 );
			Send( Command.SetFrontClockDividerOscillatorFrequency, 0x91 );
			Send( Command.SetSecondPreChargePeriod, 0x08 );
			Send( Command.SetPreChargeVoltage, 0x1F );
			Send( Command.SetVCOMHVoltage, 0x07 );
			Send( Command.SetContrastCurrent, 0x9F );
			Send( Command.MasterCurrentControl, 0x0F );
			Send( Command.SelectDefaultLinearGrayScaleTable );

			Clear();
			Update();

			Send( Command.SetDisplayModeNormal );
			Send( Command.SetDisplayOn );
		}

		/// <summary>
		/// Sets the display contrast current immediately.
		/// </summary>
		/// <param name="value">Brightness from 0 to 255. Zero does not turn the display off.</param>
		public void SetBrightness( byte value )
		{
			ThrowIfDisposed();
			Send( Command.SetContrastCurrent, value );
		}

		/// <summary>
		/// Turns the display on or off without changing the framebuffer.
		/// </summary>
		/// <param name="isVisible">Whether the display is enabled.</param>
		public void SetVisible( bool isVisible = true )
		{
			ThrowIfDisposed();
			Send( isVisible ? Command.SetDisplayOn : Command.SetDisplayOff );
		}

		/// <summary>
		/// Clears or fills the framebuffer. Call <see cref="Update"/> to send it to the display.
		/// </summary>
		public void Clear( bool on = false )
		{
			ThrowIfDisposed();

			byte value = on ? ( byte )0xFF : ( byte )0x00;

			for( int i = 0; i < frameBuffer.Length; i++ )
			{
				frameBuffer[ i ] = value;
			}
		}

		/// <summary>
		/// Converts the one-bit framebuffer to SSD1322 grayscale nibbles and writes the full frame.
		/// </summary>
		public void Update()
		{
			ThrowIfDisposed();

			Send( Command.SetColumnAddress, ( byte )columnOffset, ( byte )( columnOffset + Width / 4 - 1 ) );
			Send( Command.SetRowAddress, 0, ( byte )( Height - 1 ) );
			Send( Command.WriteRAM );

			if( transport == null )
			{
				dataCommandPin.Write( GpioPinValue.High );
			}

			for( int y = 0; y < Height; y++ )
			{
				int sourceOffset = y * BytesPerPixelRow;
				int targetOffset = 0;

				for( int sourceIndex = 0; sourceIndex < BytesPerPixelRow; sourceIndex++ )
				{
					byte pixels = this.frameBuffer[ sourceOffset + sourceIndex ];

					for( int bit = 7; bit >= 1; bit -= 2 )
					{
						byte pair = ( byte )( ( ( pixels & ( 1 << bit ) ) != 0 ? OnPixel << 4 : 0 ) |
							( ( pixels & ( 1 << ( bit - 1 ) ) ) != 0 ? OnPixel : 0 ) );

						rowBuffer[ targetOffset++ ] = pair;
					}
				}

				if( transport != null )
				{
					transport.WriteData( rowBuffer );
				}
				else
				{
					spiDevice.Write( rowBuffer );
				}
			}
		}

		/// <summary>
		/// Sends a command and, when provided, its associated data.
		/// </summary>
		/// <param name="command">The command byte to send.</param>
		/// <param name="data">The data bytes to send after the command.</param>
		private void Send( byte command, params byte[] data )
		{
			if( transport != null )
			{
				transport.WriteCommand( command );
				if( data.Length > 0 ) transport.WriteData( data );
				return;
			}

			dataCommandPin.Write( GpioPinValue.Low );
			spiDevice.Write( new[] { command } );

			if( data.Length > 0 )
			{
				dataCommandPin.Write( GpioPinValue.High );
				spiDevice.Write( data );
			}
		}

		/// <summary>
		/// Copies an MSB-first, one-bit-per-pixel bitmap into the framebuffer.
		/// </summary>
		/// <param name="bitmap">Bitmap containing at least <see cref="FrameBufferSize"/> bytes from the offset.</param>
		/// <param name="offset">First bitmap byte to copy.</param>
		public void DrawBitmap( byte[] bitmap, int offset = 0 )
		{
			ThrowIfDisposed();

			if( bitmap == null )
			{
				throw new ArgumentNullException( nameof( bitmap ) );
			}

			if( offset < 0 || offset > bitmap.Length - FrameBufferSize )
			{
				throw new ArgumentOutOfRangeException( nameof( offset ) );
			}

			Array.Copy( bitmap, offset, frameBuffer, 0, FrameBufferSize );
		}

		/// <summary>
		/// Sets one pixel in the framebuffer. Coordinates start at the upper-left corner.
		/// </summary>
		public void SetPixel( int x, int y, bool on )
		{
			ThrowIfDisposed();

			if( x < 0 || x >= Width )
			{
				throw new ArgumentOutOfRangeException( nameof( x ) );
			}

			if( y < 0 || y >= Height )
			{
				throw new ArgumentOutOfRangeException( nameof( y ) );
			}

			int index = y * BytesPerPixelRow + x / 8;
			byte mask = ( byte )( 0x80 >> ( x & 7 ) );

			if( on )
			{
				frameBuffer[ index ] |= mask;
			}
			else
			{
				frameBuffer[ index ] &= ( byte )~mask;
			}
		}

		/// <summary>
		/// Gets the framebuffer state of one pixel.
		/// </summary>
		public bool GetPixel( int x, int y )
		{
			ThrowIfDisposed();

			if( x < 0 || x >= Width )
			{
				throw new ArgumentOutOfRangeException( nameof( x ) );
			}

			if( y < 0 || y >= Height )
			{
				throw new ArgumentOutOfRangeException( nameof( y ) );
			}

			int index = y * BytesPerPixelRow + x / 8;

			return ( frameBuffer[ index ] & ( 0x80 >> ( x & 7 ) ) ) != 0;
		}

		/// <summary>
		/// Releases the GPIO pins opened by this driver. The supplied SPI device remains owned by the caller.
		/// </summary>
		public void Dispose()
		{
			if( disposed )
			{
				return;
			}

			dataCommandPin?.Dispose();
			resetPin?.Dispose();
			disposed = true;
		}

		/// <summary>
		/// Throws an <see cref="ObjectDisposedException"/> if the <see cref="Ssd1322"/> instance has been disposed.
		/// </summary>
		/// <exception cref="ObjectDisposedException">The <see cref="Ssd1322"/> instance has been disposed.</exception>
		private void ThrowIfDisposed()
		{
			if( disposed )
			{
				throw new ObjectDisposedException( nameof( Ssd1322 ) );
			}
		}
	}
}
