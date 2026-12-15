using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace RobotInterface
{
    internal class Protocol
    {
        public const byte SOF = 0xFE;
        byte CalculateChecksum(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte checksum = SOF;
            byte[] msgFunctionBytes = BitConverter.GetBytes(msgFunction);
            byte[] msgPayloadLengthBytes = BitConverter.GetBytes(msgPayloadLength);

            for (int i = 0;  i < msgFunctionBytes.Length; i++)
            {
                checksum ^= msgFunctionBytes[i];
            }
            for (int i = 0; i < msgPayloadLengthBytes.Length; i++)
            {
                checksum ^= msgPayloadLengthBytes[i];
            }
            for (int i = 0; i < msgPayload.Length; i++)
            {
                checksum ^= msgPayload[i];
            }

            return checksum;
        }

        public void UartEncode(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte[] message = new byte[msgPayloadLength + 6];

            message[0] = SOF;

            message[1] = (byte)((msgFunction >> 8) & 0x0F);
            message[2] = (byte)(msgFunction & 0x0F);

            message[3] = (byte)((msgPayloadLength >> 8) & 0x0F);
            message[4] = (byte)(msgPayloadLength & 0x0F);

            for (int i = 0; i < msgPayload.Length; i++)
            {
                message[i+5] = msgPayload[i];
            }

            message[msgPayloadLength + 5] = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);
        }
    }
}
