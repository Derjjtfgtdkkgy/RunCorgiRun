using System;
using UnityEngine;

public class Game : MonoBehaviour
{
  public UI Ui;
  public GameTimer GameTimer;
  public Corgi Corgi;
  public Music Music;
  
  public BeerPlacer BeerPlacer;
  public BonePlacer BonePlacer;
  public PillPlacer PillPlacer;
  public MoonshinePlacer MoonshinePlacer;
  
  public Sounds Sounds;

  private bool isGameRunning = false;

  public void Start()
  {
    Ui.HideGameOverScreen();
    Ui.ShowStartScreen();
    Music.PlayMenuMusic();
  }
  public void Update()
  {
    if (isGameRunning)
    {
      Ui.ShowTime();
    }
  }

  public bool isPlaying()
  {
    return isGameRunning;
  }
  
  public void OnPlayButtonClicked()
  {
    Ui.HideStartScreen();
    InitializeGame();
    Sounds.PlayPoopSound();
  }

  public void InitializeGame()
  {
    isGameRunning = true;
    GameTimer.StartTimer(10, OnTimerDone);
    StartPlacers();
    ScoreKeeper.ResetScore();
    Ui.ResetScore();
    Corgi.Reset();
    Music.PlayGameMusic();
  }

  private void StartPlacers()
  {
    BeerPlacer.StartPlacing();
    BonePlacer.StartPlacing();
    PillPlacer.StartPlacing();
    MoonshinePlacer.StartPlacing();

  }
  
  private void StopPlacers()
  {
    BeerPlacer.StopPlacing();
    BonePlacer.StopPlacing();
    PillPlacer.StopPlacing();
    MoonshinePlacer.StopPlacing();

  }

  public void OnPlayAgainButtonClicked()
  {
    Ui.HideGameOverScreen();
    InitializeGame();
    Sounds.PlayPoopSound();
  }
  public void OnTimerDone()
  {
    isGameRunning = false;
    Ui.ShowTime();
    Ui.ShowGameOverScreen();
    StopPlacers();
    Music.PlayMenuMusic();
  }
}
