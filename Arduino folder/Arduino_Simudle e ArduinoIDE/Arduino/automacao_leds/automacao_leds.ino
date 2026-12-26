const int leds[] = {2, 3, 4, 5, 6, 7, 8, 9};
const int quantidadeLeds = 8;

void setup() {
  Serial.begin(9600);

  for (int i = 0; i < quantidadeLeds; i++) {
    pinMode(leds[i], OUTPUT);
    digitalWrite(leds[i], LOW);
  }
}

void loop() {
  if (Serial.available() > 0) {
    byte estado = Serial.read();

    for (int i = 0; i < quantidadeLeds; i++) {
      bool ligado = estado & (1 << i);
      digitalWrite(leds[i], ligado ? HIGH : LOW);
    }
  }
}