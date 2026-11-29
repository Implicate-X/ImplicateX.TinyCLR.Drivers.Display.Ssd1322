# ImplicateX.TinyCLR.Drivers.Display.Ssd1322

TinyCLR driver for the Solomon Systech SSD1322 256x64 OLED display.

## Requirements

- .NET and TinyCLR OS 3.0.3.1000

## Usage

The sample `Board` supports four-wire SPI and in one of the next releases an experimental write-only 8080
interface through the MCP23S17. The default is SPI. Later, for 8080, select the mode
explicitly and call `Update()` to send a full frame:

```csharp
var board = new Board();
var display = board.Display;

display.Clear();
display.SetVisible();
display.SetBrightness( 0x80 );
display.SetPixel( 127, 31, true );
display.SetPixel( 127, 32, true );
display.SetPixel( 128, 31, true );
display.SetPixel( 128, 32, true );
display.Update();
```

The 8080 experiment requires SSD1322 BS1=1 and BS0=0, MCP23S17 port B bits 0-7
connected to SSD1322 D0-D7, and port A pins 0-4 connected to RD#, CS#, D/C#,
WR# and RES# respectively. Port A pins 5 and 6 select BS1 and BS0. Verify the
module's interface-selection wiring and compatible voltage levels before use.
RD# remains high; each byte is latched on the rising edge of WR#. Port A is
reserved by the board while writing, including its non-display output bits.
Do not change its output latch concurrently with a transfer. This experimental
path has not been validated on hardware. Three-wire SPI and 6800 transfers are
not implemented.

The framebuffer is 256x64 pixels (2048 bytes), with the leftmost pixel in the
most-significant bit of each byte. `DrawBitmap(byte[], offset)` copies a bitmap in
the same format. `SetPixel`, `Clear`, and `DrawBitmap` only modify the local
framebuffer; `Update()` transfers it to the display. The default GDDRAM column
offset is 28, which is common for 256x64 panels; pass another valid offset to
the `Ssd1322` constructor if the panel wiring requires it.

`SetBrightness(byte value)` immediately sets the contrast current from 0 to 255;
the initial value is `0x9F`. The minimum value does not turn the display off.
`SetVisible(false)` turns it off, and `SetVisible()` turns it back on without
clearing the framebuffer. Neither method requires `Update()`.

The driver opens and disposes its D/C# and optional reset GPIO pins for SPI, or
its optional reset pin with a supplied `ISsd1322Transport`. The supplied SPI
device or transport remains owned by the caller. The sample's software SPI uses D0 as
SCLK, D1 as SDIN and leaves D2 unused. Each GPIO transition goes through the
MCP23017 over I2C, so the configured SPI clock is only a target and the actual
clock can be much slower. A full update sends 8192 display data bytes; at a
measured 129 Hz clock the data transfer alone takes about 8.5 minutes. Faster
updates require a faster physical path, such as connecting SCLK and SDIN to a
hardware SPI peripheral. The board wiring must connect the signals to the
corresponding SSD1322 pins with compatible voltage levels.

## TinyCLR OS

Designed for embedded development using .NET and TinyCLR OS 3.0.3.1000.
