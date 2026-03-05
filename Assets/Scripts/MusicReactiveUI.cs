using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.UI;

public class MusicReactiveUI : MonoBehaviour
{
    [Header("References")]
    public AudioSource musicSource;   // AudioSource that is playing 
    public Image targetImage;         // UI Image  to pulse 


    //storing spectrum of sounds 
    private float[] spectrum = new float[256];
    private Color baseColor;
    private float currentBrightness;
    //debug for energy level
    public float level;
    //these can be adjusted in Unity
    public float minBrightness = 0.7f;
    public float maxBrightness = 2.0f;
    public float sensitivity = 50f;
    public float smooth = 10f;
    public Color colorA = Color.white;
    public Color colorB = Color.blue;
    public Color colorC = Color.red;
    public float colorSpeed = 0.5f;
   


    void Awake()
    {   
        //storing orginal image color 
        if (targetImage != null)
            baseColor = targetImage.color;
        //brightness at the minimum level
        currentBrightness = minBrightness;
    }


    private void Update()
    {
        //if there is no music return
        if (!musicSource) return;
        if (!musicSource.isPlaying) return;


        // GetSpectrumData reads the sound frequencies from the music
        //fill the colour spectrum with numbers from music
        musicSource.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);
        //energy level of low frequency
        float sum = 0;
        //numbe of freequency lopping through
        int bins = 32;
        //looping through freequencies
        for (int i = 0; i < bins; i++)
            //indexing spectrum with loop resutls and adding to sum
            sum += spectrum[i];

        //result is music intensity level
        level = sum / bins;

        //converting music intensity into brigthness
        float targetBrightness = minBrightness + level * sensitivity;
        targetBrightness = Mathf.Clamp(targetBrightness, minBrightness, maxBrightness);

        // prevents from rapid flickering
        currentBrightness = Mathf.Lerp(currentBrightness, targetBrightness, Time.deltaTime * smooth);

        // Create a looping time value
        float t = Mathf.PingPong(Time.time * colorSpeed, 2f);

        // Determine which colour range  are in
        Color cycleColor;

        if (t < 1f)
        {
            // Transition between white and blue
            cycleColor = Color.Lerp(colorA, colorB, t);
        }
        else
        {
            // Transition between blue and red
            cycleColor = Color.Lerp(colorB, colorC, t - 1f);
        }

        // Applying brightness to the cycling colour
        Color c = cycleColor * currentBrightness;

        // Keep original alpha
        c.a = baseColor.a;

        // Apply final colour to the UI image
        targetImage.color = c;

    }


}

//refence https://www.youtube.com/watch?time_continue=263&v=htrnH8cgrs0&embeds_referring_euri=https%3A%2F%2Fchatgpt.com%2F&source_ve_path=MTM5MTE3LDEzOTExNywyMzg1MQ
//refence https://www.youtube.com/watch?time_continue=593&v=t3kr_oBuGfo&embeds_referring_euri=https%3A%2F%2Fchatgpt.com%2F&source_ve_path=MjM4NTE
//refence https://www.youtube.com/watch?v=wtXirrO-iNA&t=1973s
//refence https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AudioSource.GetSpectrumData.html