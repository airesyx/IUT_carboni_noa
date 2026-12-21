using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

using ExtendedSerialPort_NS;
using System.IO.Ports;
using System.CodeDom;

namespace RobotInterface
{
    public class Protocol
    {
        public const byte SOF = 0xFE;
        public const int MAX_PAYLOAD_LENGTH = 256;
        private ExtendedSerialPort serialPort1;

        public Protocol(ExtendedSerialPort port)
        {
            serialPort1 = port;
        }
        public byte CalculateChecksum(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte checksum = SOF;

            checksum ^= (byte)((msgFunction >> 8) & 0xFF);
            checksum ^= (byte)(msgFunction & 0xFF);
            checksum ^= (byte)((msgPayloadLength >> 8) & 0xFF); ;
            checksum ^= (byte)(msgPayloadLength & 0xFF);
            for (int i = 0; i < msgPayloadLength; i++)
            {
                checksum ^= msgPayload[i];
            }

            return checksum;
        }

        public void UartEncodeAndSend(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte[] message = new byte[msgPayloadLength + 6];

            message[0] = SOF;

            message[1] = (byte)((msgFunction >> 8) & 0xFF);
            message[2] = (byte)(msgFunction & 0xFF);

            message[3] = (byte)((msgPayloadLength >> 8) & 0xFF);
            message[4] = (byte)(msgPayloadLength & 0xFF);

            for (int i = 0; i < msgPayloadLength; i++)
            {
                message[i+5] = msgPayload[i];
            }

            message[msgPayloadLength + 5] = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);

            serialPort1.Write(message, 0, message.Length);
        }
        
        public enum StateReception
        {
            Waiting,
            FunctionMSB,
            FunctionLSB,
            PayloadLengthMSB,
            PayloadLengthLSB,
            Payload,
            CheckSum
        };

        StateReception rcvState = StateReception.Waiting;
        int msgDecodedFunction = 0;
        int msgDecodedPayloadLength = 0;
        byte[] msgDecodedPayload = new byte[MAX_PAYLOAD_LENGTH];
        int msgDecodedPayloadIndex = 0;
        public void DecodeMessage(byte c)
        {
            switch (rcvState)
            {
                case StateReception.Waiting:
                    if (c == 0xFE)
                    {
                        Debug.WriteLine("Debut");
                        rcvState = StateReception.FunctionMSB;
                    }
                    break;

                case StateReception.FunctionMSB:
                    Debug.WriteLine("FunctionMSB");
                    msgDecodedFunction = c << 8;
                    rcvState = StateReception.FunctionLSB;
                    break;

                case StateReception.FunctionLSB:
                    Debug.WriteLine("FunctionLSB");
                    msgDecodedFunction |= c;
                    rcvState = StateReception.PayloadLengthMSB;
                    break;

                case StateReception.PayloadLengthMSB:
                    Debug.WriteLine("PayloadLengthMSB");
                    msgDecodedPayloadLength = c << 8;
                    rcvState = StateReception.PayloadLengthLSB;
                    break;

                case StateReception.PayloadLengthLSB:
                    Debug.WriteLine("PayloadLengthLSB");
                    msgDecodedPayloadLength |= c;

                    msgDecodedPayload = [];
                    if(msgDecodedPayloadLength > MAX_PAYLOAD_LENGTH)
                    {
                        rcvState = StateReception.Waiting;
                    }
                    else if (msgDecodedPayloadLength > 0 && msgDecodedPayloadLength <= MAX_PAYLOAD_LENGTH)
                    {
                        msgDecodedPayloadIndex = 0;
                        rcvState = StateReception.Payload;
                    }
                    else
                    {
                        rcvState = StateReception.CheckSum;
                    }
                    
                    break;

                case StateReception.Payload:
                    Debug.WriteLine("Payload");
                    msgDecodedPayload[msgDecodedPayloadIndex++] = c;
                    if( msgDecodedPayloadIndex >= msgDecodedPayloadLength)
                    {
                        rcvState = StateReception.CheckSum;
                    }
                break;

                case StateReception.CheckSum:
                    Debug.WriteLine("CheckSum");
                    byte receivedChecksum = c;
                    byte calculatedChecksum = CalculateChecksum(msgDecodedFunction, msgDecodedPayloadLength, msgDecodedPayload);
                    Debug.WriteLine(calculatedChecksum.ToString("X2"));
                    if (calculatedChecksum == receivedChecksum)
                    {
                        
                        Debug.WriteLine("youhou");
                    }
                    rcvState = StateReception.Waiting;
                    break;

                default:
                    rcvState = StateReception.Waiting;
                    break;
            }
        }
    }
}
