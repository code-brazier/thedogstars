package TheDogStars.Core

import System

public class RadioScanner {
    public func GetTransmission(frequency float64) string {
        if Math.Abs(frequency - 104.5) < 0.05 {
            return "WARNING: UNIDENTIFIED SIGNAL... [40°01'N 105°16'W] \"Is anyone out there?\""
        }
        else if Math.Abs(frequency - 92.3) < 0.05 {
            return "LOOP DETECTED: Automated weather buoy 45... offline."
        }

        return "STATIC..."
    }
}
