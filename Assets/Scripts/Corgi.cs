using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class Corgi : MonoBehaviour
{
    public Sounds Sounds;
    
    private SpriteRenderer corgiSpriteRenderer;
    
    public Sprite DrunkSprite;
    public Sprite NormalSprite;
    
    private bool isDrunk = false;
    private bool isPlastered = false;

    private Coroutine soberUpCoroutine;

    private int randomMoveCounter = 0;
    private int lastRandomDirection = 0;

    public Game Game;
    
    public ParticleSystem BubbleParticles;

    public UI Ui; 
    public void Awake()
    {
        corgiSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 direction)
    {
        
        direction = ApplyDrunkenness(direction);
        
        FaceCorrectDirection(direction);
        
        Vector2 movement = direction * GameParameters.CorgiMoveSpeed * Time.deltaTime;
        corgiSpriteRenderer.transform.Translate(movement);

        corgiSpriteRenderer.transform.position = SpriteTools.ConstrainToScreen(corgiSpriteRenderer);
    }

    public void Update()
    {
        if (isPlastered)
        {
            MoveRandomly();
        }
    }

    public void Reset()
    {
        isPlastered = false;
        isDrunk = false;
        ChangeToNormalSprite();
        corgiSpriteRenderer.flipX = false;
        transform.position = Vector3.zero;
    }

    private void MoveRandomly()
    {
        int direction = lastRandomDirection;
        if (randomMoveCounter == 0)
        {
            direction = Random.Range(0, 4);
            randomMoveCounter = Random.Range(GameParameters.CorgiMinimumRandomMoveLength, GameParameters.CorgiMaximumRandomMoveLength);
            lastRandomDirection =  direction;
        }

        switch (direction)
        {
            case 0:
                Move(Vector2.up);
                break;
            
            case 1:
                Move(Vector2.down);
                break;
            
            case 2:
                Move(Vector2.left);
                break;
            
            case 3:
                Move(Vector2.right);
                break;
        }
        randomMoveCounter--;
    }

    public void MoveManually(Vector2 direction)
    {
        if (!Game.isPlaying())
        {
            return;
        }
        if (isPlastered)
        {
            return;
        }
        Move(direction);
    }
    private Vector2 ApplyDrunkenness(Vector2 direction)
    {
        if (!isDrunk)
        {
            return direction;
        }

        direction.x = direction.x * -1;
        direction.y = direction.y * -1;
        
        return direction;
    }

    public void FaceCorrectDirection(Vector2 direction)
    {
        
        if (direction.x > 0)
        {
            corgiSpriteRenderer.flipX = false;
        }
            
        // if moving left
            // flip
        else if (direction.x < 0)
        {
            corgiSpriteRenderer.flipX = true;
        }    
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Beer")
        {
            GetDrunk();
            Sounds.PlayBeerSound();
            Destroy(other.gameObject);
        }

        if (other.tag == "Bone")
        {
            AddPointToScore();
            Sounds.PlayBoneSound();
            Destroy(other.gameObject);
        }

        if (other.tag == "Pill")
        {
            SoberUp();
            Sounds.PlayPillSound();
            Destroy(other.gameObject);
        }
    }

    private void AddPointToScore()
    {
        ScoreKeeper.AddPoint();
        Ui.ShowScore();
    }

    private void GetDrunk()
    {
        isDrunk =  true;
        Inebriate();
    }

    private void StartSoberingUp()
    {
        if (soberUpCoroutine != null)
        {
            StopCoroutine(soberUpCoroutine);
        }
        soberUpCoroutine = StartCoroutine(CountdownUntilSober());
    }

    IEnumerator CountdownUntilSober()
    {
        yield return new WaitForSeconds(GameParameters.CorgiDrunkSeconds);
        SoberUp();
    }

    private void SoberUp()
    {
        isDrunk =  false;
        isPlastered = false;
        ChangeToNormalSprite();
        BubbleParticles.Stop();
    }

    private void ChangeToNormalSprite()
    {
        corgiSpriteRenderer.sprite = NormalSprite;
    }

    private void ChangeToDrunkSprite()
    {
        corgiSpriteRenderer.sprite = DrunkSprite;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Moonshine")
        {
            GetPlastered();
            Sounds.PlayMoonshineSound();
            Destroy(other.gameObject);
        }
    }

    private void GetPlastered()
    {
        isPlastered = true;
        Inebriate();
    }

    private void Inebriate()
    {
        ChangeToDrunkSprite();
        StartSoberingUp();
        BubbleParticles.Play();
    }
}
