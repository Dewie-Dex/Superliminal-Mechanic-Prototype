using UnityEngine;

public class FirstPersonCameraRotation : MonoBehaviour
{
    /* GAM102-1-2500973 Superliminal Mechanic
Copyright (C) 2025  Yan Tikhonova

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.*/

    public GameObject player;
    public float downRotationLimit;
    public float upRotationLimit;
    private Vector2 rotation = Vector2.zero;
    public AudioSource footsteps;

    public float speed;
    private CharacterController characterController;

    void Start()
    {
       characterController = GetComponent<CharacterController>();
        footsteps = GetComponent<AudioSource>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // camera rotation
        rotation.x += Input.GetAxis("Mouse X");
        rotation.y += Input.GetAxis("Mouse Y");
        rotation.y = Mathf.Clamp(rotation.y, downRotationLimit, upRotationLimit);
        var xQuat = Quaternion.AngleAxis(rotation.x, Vector3.up);
        var yQuat = Quaternion.AngleAxis(rotation.y, Vector3.left);

        player.transform.localRotation = xQuat * yQuat;

        // movement
        float moveInput = Input.GetAxis("Vertical");
        Vector3 moveDirection = transform.forward * moveInput * speed * Time.deltaTime;
        float sideInput = Input.GetAxis("Horizontal");
        Vector3 sideDirection = transform.right * sideInput * speed * Time.deltaTime;
        moveDirection.y = 0;
        if (moveInput == 0 && sideInput == 0)
        {
            footsteps.mute = true;
        }
        else
        {
            footsteps.mute = false;
        }
            characterController.Move(moveDirection);
        characterController.Move(sideDirection);

    }
}