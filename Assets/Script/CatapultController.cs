
using UnityEngine;
using System.Collections;

public class CatapultController : MonoBehaviour
{
    [Header("Mecanismo")]
    public HingeJoint hinge;
    public Rigidbody catapultArm;
    //
    [Header("Proyectil")]
    public Rigidbody projectilePrefab;
    public Transform launchPoint;

    [Header("Potencia")]
    public float launchForce = 18f;
    public float upwardForce = 0.4f;
    public float motorForce = 1000f;
    public float motorSpeed = -600f;

    private bool canLaunch = true;

    public void Launch()
    {
        if (!canLaunch)
            return;

        StartCoroutine(LaunchRoutine());
    }

    IEnumerator LaunchRoutine()
    {
        canLaunch = false;

        // Activar el motor del Hinge Joint
        JointMotor motor = hinge.motor;
        motor.force = motorForce;
        motor.targetVelocity = motorSpeed;

        hinge.motor = motor;
        hinge.useMotor = true;

        // Esperar un instante para mover el brazo
        yield return new WaitForSeconds(0.2f);

        hinge.useMotor = false;

        // Crear la pelota
        Rigidbody projectile = Instantiate(
            projectilePrefab,
            launchPoint.position,
            launchPoint.rotation
        );

        // Dirección basada en la orientación del brazo
        Vector3 direction =
            catapultArm.transform.forward +
            catapultArm.transform.up * upwardForce;

        direction.Normalize();

        // Aplicar fuerza física
        projectile.AddForce(
            direction * launchForce,
            ForceMode.Impulse
        );

        yield return new WaitForSeconds(0.8f);

        canLaunch = true;
    }
}
