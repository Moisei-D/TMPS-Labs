using TMPSLabs.Lab3.Application;
using TMPSLabs.Lab3.Infrastructure;

var game = new GameFacade(
    new ConsoleGameInput(),
    new ConsoleGameOutput(),
    new SystemRandomGenerator());

game.Play();
