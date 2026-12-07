#ifndef TIMER_H
#define TIMER_H
void InitTimer1(void);
void SetFreqTimer1(float freq);
void InitTimer23(void);
void InitTimer4(void);
void SetFreqTimer4(float freq);

extern unsigned long timestamp;
extern unsigned long tick;

#endif /* TIMER_H */