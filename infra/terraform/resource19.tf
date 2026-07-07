# Resource 19

resource "aws_instance" "resource_19" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-19"
  }
}
