using System;
// Please use SSD1322.txt for detailed information about the commands and their parameters.

namespace ImplicateX.TinyCLR.Drivers.Display
{
	public sealed partial class Ssd1322
	{
		public sealed partial class Command
		{
			/// <summary>
			/// This command is sent to enable the Gray Scale Table setting (command B8h).
			/// </summary>
			public const byte EnableGrayScaleTable = 0x00;

			/// <summary>
			/// Set Column Address (15h)
			/// </summary>
			/// <remarks>
			/// This triple byte command specifies column start address and end address of the display data RAM.
			/// This command also sets the column address pointer to column start address.
			/// This pointer is used to define the current read/write column address in graphicdisplay data RAM.
			/// If horizontal address increment mode is enabled by command A0h, after finishing read/write one column data,
			/// it is incremented automatically to the next column address.
			/// Whenever the column address pointer finishes accessing the end column address, it is reset back
			/// to start column address and the row address is incremented to the next row.
			/// </remarks>
			public const byte SetColumnAddress = 0x15;

			/// <summary>
			/// Command to write data to display RAM.
			/// </summary>
			/// <remarks>
			/// After entering this single byte command, data entries will be written into the display RAM 
			/// until another command is written. Address pointer is increased accordingly. 
			/// This command must be sent before write data	into RAM.
			/// </remarks>
			public const byte WriteRAM = 0x5C;

			/// <summary>
			/// Specifies the command to read display RAM.
			/// </summary>
			/// <remarks>
			/// After entering this single byte command, data is read from display RAM until another command is written. 
			/// Address pointer is increased accordingly. This command must be sent before read data from RAM.
			/// </remarks>
			public const byte ReadRAM = 0x5D;

			/// <summary>
			/// This triple byte command specifies row start address and end address of the display data RAM.
			/// </summary>
			/// <remarks>
			/// This command also sets the row address pointer to row start address.<br/>
			/// This pointer is used to define the current read/write row address in graphic display data RAM. 
			/// If vertical address increment mode is enabled by command A0h, after finishing read/write one row data, 
			/// it is incremented automatically to the next row address.Whenever the row address pointer 
			/// finishes accessing the end row address, it is reset back to start row address.
			/// </remarks>
			public const byte SetRowAddress = 0x75;

			/// <summary>
			/// This command has multiple configurations and each bit setting is described as follows:
			/// </summary>
			/// <remarks>
			/// <list type="bullet">
			/// <item>Address increment mode (A[0])</item>
			/// <item>Column Address Remap (A[1])</item>
			/// <item>Nibble Remap (A[2])</item>
			/// <item>COM scan direction Remap (A[4])</item>
			/// <item>Odd even split of COM pins (A[5])</item>
			/// <item>Set Dual COM mode (B[4])</item>
			/// </list>
			/// </remarks>
			public const byte SetRemapAndDualCOMLineMode = 0xA0;

			/// <summary>
			/// This command is used to set Display Start Line register to determine starting address of display RAM 
			/// to be displayed by selecting a value from 0 to 127. 
			/// </summary>
			public const byte SetDisplayStartLine = 0xA1;

			/// <summary>
			/// This command specifies the mapping of display start line (it is assumed that COM0 is the display start line, 
			/// display start line register equals to 0) to one of COM0-127.
			/// </summary>
			public const byte SetDisplayOffset = 0xA2;

			/// <summary>
			/// Normal Display (A6h)
			/// </summary>
			/// <remarks>
			/// Reset the above effect and turn the data to ON at the corresponding gray level.
			/// </remarks>
			public const byte SetDisplayModeNormal = 0xA6;

			/// <summary>
			/// Set Entire Display ON (A5h)
			/// </summary>
			/// <remarks>
			/// Force the entire display to be at gray scale “GS15” regardless of the contents of the display data RAM.
			/// </remarks>
			public const byte SetDisplayModeAllOn = 0xA5;

			/// <summary>
			/// Set Entire Display OFF (A4h)
			/// </summary>
			/// <remarks>
			/// Force the entire display to be at gray scale level “GS0” regardless of the contents of the display data.
			/// </remarks>
			public const byte SetDisplayModeAllOff = 0xA4;

			/// <summary>
			/// Inverse Display (A7h)
			/// </summary>
			/// <remarks>
			/// The gray level of display data are swapped such that “GS0” ↔ “GS15”, “GS1” ↔ “GS14”, …
			/// </remarks>
			public const byte SetDisplayModeInverse = 0xA7;

			/// <summary>
			/// Command to enable partial display mode.
			/// </summary>
			/// <remarks>
			/// The partial mode display area is defined this triple byte command. 
			/// Figure 10-14 shows an example of enabling the partial mode display with start row address A[ 6:0 ] = 20h 
			/// and end start row address B[ 6:0 ] = 5Fh at MUX	ratio = 128
			/// </remarks>
			public const byte EnablePartialDisplay = 0xA8;

			/// <summary>
			/// Exits partial display mode.
			/// </summary>
			/// <remarks>
			/// This single byte command is sent to exit the partial mode display area (command A8h).
			/// </remarks>
			public const byte ExitPartialDisplay = 0xA9;

			/// <summary>
			/// Command code for selecting the display’s function configuration.
			/// </summary>
			/// <remarks>This double byte command is used to enable or disable the VDD regulator.
			/// The internal VDD regulator is enabled when bit A[ 0 ] is set to 1b,
			/// and disabled when A[ 0 ] is set to 0b.
			/// </remarks>
			public const byte SetFunctionSelection = 0xAB;

			/// <summary>
			/// Disables the display.
			/// </summary>
			/// <remarks>These single byte command is used to turn the OLED panel display OFF.<br/>
			/// When the display is OFF( command AEh ), those circuits will be turned off, 
			/// the segment is in VSS state and common is in high impedance state.
			/// </remarks>
			public const byte SetDisplayOff = 0xAE;

			/// <summary>
			/// Enables the display.
			/// </summary>
			/// <remarks>These single byte command is used to turn the OLED panel display ON.<br/>
			/// When the display is ON( command AFh ), the selected circuits by Set Master Configuration command will be turned ON. 
			/// </remarks>
			public const byte SetDisplayOn = 0xAF;

			/// <summary>
			/// This double byte command sets the length of phase 1 and 2 of segment waveform of the driver.
			/// </summary>
			/// <remarks>
			/// <list type="bullet">
			/// <item>Phase 1 (A[ 3:0 ]): Set the period from 5 to 31 in the unit of 2 DCLKs</item><br/>
			/// <description>A larger capacitance of the OLED pixel may require longer period to discharge the previous data charge completely.</description>
			/// <br/>
			/// <item>Phase 2 (A[ 7:4 ]): Set the period from 3 to 15 in the unit of DCLKs</item><br/>
			/// <description>A longer period is needed to charge up a larger capacitance of the OLED pixel to the target voltage VP.</description>
			/// </list>
			/// </remarks>
			public const byte SetPhaseLength = 0xB1;

			/// <summary>
			/// Sets the front clock divide ratio and oscillator frequency.
			/// </summary>
			/// <remarks>
			/// <list type="bullet">
			/// <item>Front Clock Divide Ratio(A[3:0])</item><br/>
			/// <description>Set the divide ratio to generate DCLK( Display Clock ) from CLK.<br/>
			/// The divide ratio is from 1 to 16, with reset value = 1. Please refer to Section 8.5 for the detail relationship of DCLK and CLK.</description>
			/// <br/>
			/// <item>Oscillator Frequency (A[7:4])</item><br/>
			/// <description>Program the oscillator frequency Fosc which is the source of CLK if CLS pin is pulled HIGH. The 4-bit value results in 16 different frequency settings being available.</description>
			/// </list>
			/// </remarks>
			public const byte SetFrontClockDividerOscillatorFrequency = 0xB3;

			/// <summary>
			/// Command code for configuring the GPIO pins.
			/// </summary>
			/// <remarks>
			/// 
			/// </remarks>
			public const byte SetGPIO = 0xB5;

			/// <summary>
			/// This double byte command is used to set the phase 3 second pre-charge period.
			/// </summary>
			/// <remarks>
			/// The period of phase 3 can be programmed by command B6h and it is ranged from 0 to 15 DCLK's.
			/// </remarks>
			public const byte SetSecondPreChargePeriod = 0xB6;

			/// <summary>
			/// This command is used to set each individual gray scale level for the display.
			/// </summary>
			/// <remarks>
			/// Except gray scale levels GS0 that has no pre - charge and current drive, 
			/// each gray scale level is programmed in the length of current drive stage pulse width with unit of DCLK. 
			/// The longer the length of the pulse width, the brighter the OLED pixel when it’s turned ON. 
			/// Following the command B8h, the user has to set the gray scale setting for GS1, GS2, …,GS14, GS15 
			/// one by one in sequence.
			/// </remarks>
			public const byte SetGrayScaleTable = 0xB8;

			/// <summary>
			/// This single byte command reloads the preset linear Gray Scale table.
			/// </summary>
			/// <remarks>
			/// GS0 = Gamma Setting 0, GS1 = Gamma Setting 0, GS2 = Gamma Setting 2, ... 
			/// GS14 = Gamma Setting 104, GS14 = Gamma Setting 112.
			/// </remarks>
			public const byte SelectDefaultLinearGrayScaleTable = 0xB9;

			/// <summary>
			/// This double byte command sets the first pre-charge voltage (phase 2) level of segment pins.
			/// </summary>
			/// <remarks>
			/// The level of precharge voltage is programmed with reference to VCC.
			/// </remarks>
			public const byte SetPreChargeVoltage = 0xBB;

			/// <summary>
			/// This double byte command sets the high voltage level of common pins, VCOMH.
			/// </summary>
			/// <remarks>
			///  The level of VCOMH is programmed with reference to VCC.
			/// </remarks>
			public const byte SetVCOMHVoltage = 0xBE;

			/// <summary>
			/// This double byte command is used to set Contrast Setting of the display.
			/// </summary>
			/// <remarks>
			///  The chip has 256 contrast steps from 00h to FFh. 
			///  The segment output current ISEG increases linearly with the contrast step, which results in brighter display.
			/// </remarks>
			public const byte SetContrastCurrent = 0xC1;

			/// <summary>
			/// This double byte command is to control the segment output current by a scaling factor.
			/// </summary>
			/// <remarks>
			/// The chip has 16	master control steps, with the factor ranges from 1 [ 0000b ] to 16 [ 1111b – default ].<br/>
			/// The smaller the master current value, the dimmer the OLED panel display is set.<br/>
			/// For example, if original segment output current is 160uA at scale factor = 16, 
			/// setting scale factor to 8 would reduce the current to 80uA.
			/// </remarks>
			public const byte MasterCurrentControl = 0xC7;

			/// <summary>Sets the display multiplex ratio (CAh).</summary>
			public const byte SetMultiplexRatio = 0xCA;

			/// <summary>Unlocks the command interface (FDh).</summary>
			public const byte SetCommandLock = 0xFD;
		}
	}
}
