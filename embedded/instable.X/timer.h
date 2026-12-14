#ifndef TIMER_H
#define TIMER_H
void InitTimer1(void);
void SetFreqTimer1(float freq);
void InitTimer23(void);
void InitTimer4(void);
void SetFreqTimer4(float freq);

extern volatile unsigned long timestamp;
extern volatile unsigned long tick;

#endif /* TIMER_H */