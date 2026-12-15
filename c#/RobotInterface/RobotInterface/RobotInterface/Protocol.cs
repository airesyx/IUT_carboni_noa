using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

using ExtendedSerialPort_NS;
using System.IO.Ports;
using System.Windows;

namespace RobotInterface
{
    internal static class Protocol
    {
        public const byte SOF = 0xFE;
        byte CalculateChecksum(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte checksum = SOF;
            byte[] msgFunctionBytes = new byte[2];
            byte[] msgPayloadLengthBytes = new byte[2];

            msgFunctionBytes[0] = (byte)((msgFunction >> 8) & 0x0F);
            msgFunctionBytes[1] = (byte)(msgFunction & 0x0F);
            msgPayloadLengthBytes[0] = (byte)((msgPayloadLength >> 8) & 0x0F); ;
            msgPayloadLengthBytes[1] = (byte)(msgPayloadLength & 0x0F); ;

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

        public byte[] UartEncodeAndSend(int msgFunction, int msgPayloadLength, byte[] msgPayload)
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


            return message;
        }
    }
}
