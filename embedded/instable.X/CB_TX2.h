/* 
 * File:   CB_TX2.h
 * Author: E306-PC3
 *
 * Created on 27 novembre 2026, 09:27
 */

#ifndef CB_TX2_H
#define	CB_TX2_H

#ifdef	__cplusplus
extern "C" {
#endif

#define CBTX2_BUFFER_SIZE 128
    
void SendMessage(unsigned char* message, int length);
void CB_TX2_Add(unsigned char value);
unsigned char CB_TX2_Get(void);
void SendOne();
unsigned char CB_TX2_IsTranmitting(void);
int CB_TX2_GetRemainingSize(void);
int CB_TX2_GetDataSize(void);

#ifdef	__cplusplus
}
#endif

#endif	/* CB_TX2_H */

