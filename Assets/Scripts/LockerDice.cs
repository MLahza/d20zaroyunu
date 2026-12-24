using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Soyunma odasındaki zar: yerinde döner, bir yüzü öne gelince sayıyı gösterir.
public class LockerDice : MonoBehaviour
{
    const float SpinTime = 0.7f, SnapTime = 0.18f;
    static readonly Vector2 SpinVelocity = new Vector2(900f, 500f);

    public D20Ball3D ball;
    public Text valueText;

    void OnEnable()
    {
        ball.SetOrientation(ball.FrontFaceTarget());
    }

    public IEnumerator Roll(int result)
    {
        valueText.text = "";
        for (float t = 0f; t < SpinTime; t += Time.unscaledDeltaTime)
        {
            ball.Roll(SpinVelocity * (1.2f - t / SpinTime), 0f, Time.unscaledDeltaTime);
            yield return null;
        }
        Quaternion from = ball.orientation, to = ball.FrontFaceTarget();
        for (float t = 0f; t < SnapTime; t += Time.unscaledDeltaTime)
        {
            ball.SetOrientation(Quaternion.Slerp(from, to, t / SnapTime));
            yield return null;
        }
        ball.SetOrientation(to);
        valueText.text = result.ToString();
    }
}
