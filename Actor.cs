using SFML.System;
using SFML.Window;
using SFML.Graphics;

namespace spaceinv;

public class Actor : Entity
{
    protected float speed;
    protected int directionX;
    protected int directionY;
    public bool shooting;
    public bool isMoving;
    protected Vector2f originalPosition;

    protected List<Bullet> bullets = new List<Bullet>();

    public float bulletX { get; set; }
    public float bulletY { get; set; }
    
    protected static Vector2f ToVectorX(int dirX)
    {
        if(dirX == 1) return new Vector2f(1, 0); //Höger
        if (dirX == -1) return new Vector2f(-1, 0); //Vänster
        return new Vector2f(0, 0); //Stilla, om nåt går fel.
    }
    protected static Vector2f ToVectorY(int dirY)
    {
        if (dirY == 1) return new Vector2f(0, 1); //Ner
        if (dirY ==-1) return new Vector2f(0, -1); // Upp
        return new Vector2f(0, 0);
    }
    protected virtual int PickDirectionX(Scene scene) { return 0;}
    protected virtual int PickDirectionY(Scene scene) { return 0;}
    
    public Actor() : base("sheet", "kenvector_future_thin")
    {
        
    }

    public override void Create(Scene scene)
    {
        base.Create(scene);
        originalPosition  = Position;
        Reset();
    }

    public override void Update(Scene scene, float deltaTime)
    {
        Move(deltaTime);
        base.Update(scene, deltaTime);
        directionX = PickDirectionX(scene);
        directionY = PickDirectionY(scene);
        Position += ToVectorX(directionX) * (speed * deltaTime) + ToVectorY(directionY) * (speed * deltaTime);

        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            if (bullets[i].bulletY < 0 || bullets[i].bulletY > 950 ||
                bullets[i].bulletX < 0 || bullets[i].bulletX > 950)
            {
                bullets.RemoveAt(i);

            }
        }
    }

    public override void Render(RenderTarget target)
    {
        base.Render(target);
    }
    protected void Reset()
    {
        Position = originalPosition;
    }

    public virtual void Shoot(string ownertag)
    {
        Bullet bullet = new Bullet(ownertag,  bulletX, bulletY);
        bullets.Add(bullet);
    }

    protected virtual void Move(float deltaTime)
    {
        var newPos = sprite.Position;
        newPos += velocity * deltaTime * speed;
        switch (sprite.Position.X)
        {
            case  844:
                sprite.Position = newPos;
                break;
            case > 56:
                sprite.Position = newPos;
                break;
        }
        switch (sprite.Position.Y)
        {
            case < 862:
                sprite.Position = newPos;
                break;
            case > 38:
                sprite.Position = newPos;
                break;
        }
        
    }
}