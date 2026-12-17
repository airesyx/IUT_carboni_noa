using System;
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
        Robot robot;

        public Protocol(ExtendedSerialPort port, Robot rob)
        {
            serialPort1 = port;
            robot = rob;
        }
        public byte CalculateChecksum(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte checksum = SOF;
            byte[] msgFunctionBytes = new byte[2];
            byte[] msgPayloadLengthBytes = new byte[2];

            msgFunctionBytes[0] = (byte)((msgFunction >> 8) & 0xFF);
            msgFunctionBytes[1] = (byte)(msgFunction & 0xFF);
            msgPayloadLengthBytes[0] = (byte)((msgPayloadLength >> 8) & 0xFF); ;
            msgPayloadLengthBytes[1] = (byte)(msgPayloadLength & 0xFF); ;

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

        public void UartEncodeAndSend(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte[] message = new byte[msgPayloadLength + 6];

            message[0] = SOF;

            message[1] = (byte)((msgFunction >> 8) & 0xFF);
            message[2] = (byte)(msgFunction & 0xFF);

            message[3] = (byte)((msgPayloadLength >> 8) & 0xFF);
            message[4] = (byte)(msgPayloadLength & 0xFF);

            for (int i = 0; i < msgPayload.Length; i++)
            {
                message[i+5] = msgPayload[i];
            }

            message[msgPayloadLength + 5] = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);

            //serialPort1.Write(message, 0, message.Length);

            for (int i = 0; i<message.Length; i++)
            {
                robot.byteListReceived.Enqueue(message[i]);
            }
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
                    if(c == 0xFE)
                    {
                        msgDecodedFunction = 0;
                        rcvState = StateReception.FunctionMSB;
                    }
                break;

                case StateReception.FunctionMSB:
                    msgDecodedFunction = c<<8;
                    rcvState = StateReception.FunctionLSB;
                    break;

                case StateReception.FunctionLSB:
                    msgDecodedFunction |= c;
                    rcvState = StateReception.PayloadLengthMSB;
                    break;

                case StateReception.PayloadLengthMSB:
                    msgDecodedPayloadLength = 0;
                    msgDecodedPayloadLength = c << 8;
                    rcvState = StateReception.PayloadLengthLSB;
                    break;

                case StateReception.PayloadLengthLSB:
                    msgDecodedPayloadLength |= c;
                   
                    if(msgDecodedPayloadLength > 0 && msgDecodedPayloadLength <= MAX_PAYLOAD_LENGTH)
                    {
                        msgDecodedPayload = new byte[msgDecodedPayloadLength];
                        msgDecodedPayloadIndex = 0;
                        rcvState = StateReception.Payload;
                    }
                    else
                    {
                        rcvState = StateReception.CheckSum;
                    }
                    
                    break;

                case StateReception.Payload:
                    msgDecodedPayload[msgDecodedPayloadIndex++] = c;
                    if( msgDecodedPayloadIndex >= msgDecodedPayloadLength)
                    {
                        rcvState = StateReception.CheckSum;
                    }
                break;

                case StateReception.CheckSum:
                    byte receivedChecksum = c;
                    byte calculatedChecksum = CalculateChecksum(msgDecodedFunction, msgDecodedPayloadLength, msgDecodedPayload);
                    robot.byteListReceived.Enqueue(calculatedChecksum);
                    if (calculatedChecksum == receivedChecksum)
                    {
                        CodeThrowExceptionStatement("a");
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
