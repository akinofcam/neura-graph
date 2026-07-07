# Resource 13

resource "aws_instance" "resource_13" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-13"
  }
}
