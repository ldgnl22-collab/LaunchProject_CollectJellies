using UnityEngine;
using UnityEngine.UI;

/// <summary> 인게임 결과창 별 계산 및 결과 텍스트/별 이미지 갱신을 전담하는 프레젠터 </summary>
public sealed class GameResultPresenter
{
    public static float CalculateHalfStepStars(int jellyCount, int jelliesForThreeStars)
    {
        int target = Mathf.Max(1, jelliesForThreeStars);
        float rawStars = Mathf.Clamp((float)jellyCount / target * 3f, 0f, 3f);
        return Mathf.Floor(rawStars * 2f + 0.0001f) * 0.5f;
    }

    public static float SnapHalfStep(float starProgress)
    {
        return Mathf.Floor(Mathf.Clamp(starProgress, 0f, 3f) * 2f + 0.0001f) * 0.5f;
    }

    public static void ApplyStarFillImages(Image[] fillImages, float starProgress)
    {
        if (fillImages == null)
        {
            return;
        }

        float clamped = Mathf.Clamp(starProgress, 0f, fillImages.Length);
        for (int i = 0; i < fillImages.Length; i++)
        {
            Image img = fillImages[i];
            if (img == null)
            {
                continue;
            }

            float rawFill = Mathf.Clamp01(clamped - i);
            float snappedFill = Mathf.Floor(rawFill * 2f + 0.0001f) * 0.5f;
            if (!img.gameObject.activeSelf)
            {
                img.gameObject.SetActive(true);
            }

            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
            img.fillAmount = snappedFill;
        }
    }

    public static void ApplyDiscreteStars(Image[] starImages, int savedStarCount, Sprite goldSprite, Sprite emptySprite)
    {
        if (starImages == null)
        {
            return;
        }

        bool hasBothSprites = goldSprite != null && emptySprite != null;
        for (int i = 0; i < starImages.Length; i++)
        {
            Image img = starImages[i];
            if (img == null)
            {
                continue;
            }

            bool earned = i < savedStarCount;
            if (hasBothSprites)
            {
                img.gameObject.SetActive(true);
                img.sprite = earned ? goldSprite : emptySprite;
            }
            else
            {
                img.gameObject.SetActive(earned);
            }
        }
    }

    public static string FormatScore(int score, bool isChallengeMode)
    {
        return isChallengeMode ? $"{score:N0}m" : score.ToString("N0");
    }

    public static void SetResultTexts(Text scoreTxt, Text jellyCntTxt, string scoreStr, string jellyStr)
    {
        if (scoreTxt != null)
        {
            scoreTxt.text = scoreStr;
        }

        if (jellyCntTxt != null)
        {
            jellyCntTxt.text = jellyStr;
        }
    }
}
