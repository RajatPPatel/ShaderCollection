using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Net : MonoBehaviour
{
    private float netResistance = 0.5f;

    public Material rippleMaterial;
    public float rippleWidth = 0.1f;
    public float rippleStrength = 1.0f;
    public Vector3 rippleDirection = Vector3.up; // Control the ripple direction
    public float maxRippleTime = 1.0f; // Default duration of the ripple effect
    public float brightness = 1f;

    // New variables for adjustable ranges
    public float minRippleStrength = 0.1f;
    public float maxRippleStrength = 5.0f;
    public float minRippleTime = 0.1f;
    public float maxRippleEffectTime = 2.0f;
    public float minRippleWidth = 0.1f;
    public float maxRippleWidth = 0.5f;

    // Variables for ball speed thresholds
    public float minBallSpeedThreshold = 7.0f;
    public float maxBallSpeed = 20.0f;

    private Vector4 rippleOrigin;
    private bool isRippling = false;
    private float rippleTime = 0.0f;

    private string brightnessParameter = "_Brightness";
    private string ripplePercentageParameter = "_RipplePercentage";
    private string rippleIntensityParameter = "_RippleIntensity";
    private string rippleCenterParameter = "_RippleCenter";
    private string rippleWidthParameter = "_RippleDistance";
    public string BrightnessParameter { get => brightnessParameter; }
    public string RipplePercentageParameter { get => ripplePercentageParameter; }
    public string RippleIntensityParameter { get => rippleIntensityParameter; }
    public string RippleCenterParameter { get => rippleCenterParameter; }
    public string RippleWidthParameter { get => rippleWidthParameter; }
    
    private string ballTag = "Ball";


    void Start()
    {
        //rippleMaterial.SetFloat("_RippleWidth", rippleWidth);
        //rippleMaterial.SetFloat("_RippleStrength", rippleStrength);
        //rippleMaterial.SetVector("_RippleDirection", rippleDirection.normalized);
        rippleMaterial.SetFloat(ripplePercentageParameter, 1);
        rippleMaterial.SetFloat(rippleIntensityParameter, 0);

        rippleMaterial.SetFloat(brightnessParameter, brightness);

    }

    void Update()
    {
        if (isRippling)
        {
            rippleTime += Time.deltaTime;
            rippleTime = Mathf.Clamp(rippleTime, 0.0f, maxRippleTime);
            float perc = rippleTime / maxRippleTime;
            rippleMaterial.SetFloat(ripplePercentageParameter, perc);

            if (rippleTime >= maxRippleTime)
            {
                StopRipple();
            }
        }
    }

    public void StartRipple(Vector3 impactPoint, float ballSpeed)
    {
        if (ballSpeed < minBallSpeedThreshold) return;

        rippleOrigin = new Vector4(impactPoint.x, impactPoint.y, impactPoint.z, 0);
        rippleMaterial.SetVector(rippleCenterParameter, rippleOrigin);

        // Calculate the normalized speed factor between min threshold and max ball speed
        float speedFactor = (ballSpeed - minBallSpeedThreshold) / (maxBallSpeed - minBallSpeedThreshold);
        speedFactor = Mathf.Clamp01(speedFactor); // Ensure the factor is between 0 and 1

        // Adjust ripple strength, time, and width based on speed factor
        float adjustedStrength = Mathf.Lerp(minRippleStrength, maxRippleStrength, speedFactor);
        float adjustedRippleTime = Mathf.Lerp(minRippleTime, maxRippleEffectTime, speedFactor);
        float adjustedRippleWidth = Mathf.Lerp(minRippleWidth, maxRippleWidth, speedFactor);

        rippleMaterial.SetFloat(rippleIntensityParameter, adjustedStrength);
        rippleMaterial.SetFloat(rippleWidthParameter, adjustedRippleWidth);
        maxRippleTime = adjustedRippleTime;

        isRippling = true;
        rippleTime = 0.0f; // Reset ripple time
    }

    private void StopRipple()
    {
        isRippling = false;
        rippleMaterial.SetFloat(rippleIntensityParameter, 0);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag.Equals(ballTag))
        {
            collision.rigidbody.velocity *= netResistance;

            Vector3 impactPoint = collision.contacts[0].point;
            float ballSpeed = collision.relativeVelocity.magnitude;
            StartRipple(impactPoint, ballSpeed);

        }
    }


    public Material GetNetMaterial()
    {
        return rippleMaterial;
    }
}